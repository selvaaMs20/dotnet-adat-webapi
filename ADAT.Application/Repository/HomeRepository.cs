using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.DBModels;
using ADATAuditProcessApp.Repository.Definitions;
using ADAT.Domain.DBModels;

namespace ADATAuditProcessApp.Repository
{
    public class HomeRepository : IHomeRepository
    {
        private readonly ADATDBContext _adatDBContext;
        
        public HomeRepository(ADATDBContext adatDBContext)
        {
            _adatDBContext = adatDBContext ??
                throw new ArgumentNullException(nameof(adatDBContext));
            
        }

        //public async  Task<List<MenuItem>> GetMenuItems()
        //{
        //    try
        //    {
        //        List<MenuItem> response =  _adatDBContext.MenuItems.OrderBy(singleData=>singleData.DisplayOrder).ToList();
        //            return response;
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        //public  string CreateMenuItem(MenuItem menuItem)
        //{     
        //    try
        //    {
                
        //        if (menuItem != null)
        //        {      
        //            _adatDBContext.Add(menuItem);
        //            _adatDBContext.SaveChanges();
        //            return "Menu Item Created Successfully.";
        //        }
        //        else
        //        {
        //            return "Menu Item Creation Failed";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
               
        //        throw;
        //    }
        //}

        //public string UpdateMenuItem(MenuItem updateItem)
        //{
        //    try
        //    {

        //        var menuItem = _adatDBContext.MenuItems.Where(o => o.Id == updateItem.Id).FirstOrDefault();
        //        if (menuItem != null )
        //        {
        //            menuItem.Link=updateItem.Link;
        //            menuItem.Icon=updateItem.Icon;
        //            menuItem.Title=updateItem.Title;
        //            _adatDBContext.Update(menuItem);
        //            _adatDBContext.SaveChanges();
        //            return "Menu Item Updated Successfully.";
        //        }
        //        else
        //        {
        //            return "Menu Item Updation Failed";
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        //public string DeleteMenuItem(int id)
        //{
        //    try
        //    {

        //        if (id != null)
        //        {
        //            var menuItem = _adatDBContext.MenuItems.Where(o => o.Id == id).FirstOrDefault();
        //            _adatDBContext.Remove(menuItem);
        //            _adatDBContext.SaveChanges();
        //            return "Menu Item Deleted Successfully.";
        //        }
        //        else
        //        {
        //            return "Menu Item Deletion Failed";
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}
    }
}