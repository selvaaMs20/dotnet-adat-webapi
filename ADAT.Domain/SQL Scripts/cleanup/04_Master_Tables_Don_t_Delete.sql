CREATE or Alter PROCEDURE MasterDataDelWithReSeed
AS
declare @tablename varchar(MAx)
DECLARE tableList CURSOR FOR select TableName from mastertablenames where ToReseed=1
OPEN tableList
FETCH next from tableList into @tableName
WHILE @@FETCH_STATUS = 0  
 begin
    --print @tableName
	DECLARE @query VARCHAR(MAX)
	set @query = 'select * from ' +@tableName
	EXEC (@query)
	--delete from @tableName
	--DBCC CHECKIDENT (@tableName, RESEED, 0);
	FETCH next from tableList into @tableName
 end
CLOSE tableList
DeAllocate tableList
GO;