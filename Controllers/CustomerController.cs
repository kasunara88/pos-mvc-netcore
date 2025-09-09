using Microsoft.AspNetCore.Mvc;

namespace pos_mvc.Controllers;

public class CustomerController
{
    public string Index()
    {
        return "This is Customer";
    }
    
    [HttpPost]
    public string AddCustomer()
    {
        return "Add Customer";
    }
    
    [HttpPost]
    public string EditCustomer(int? id)
    {
        return "Edit Customer";
    }
    
    [HttpDelete]
    public string DeleteCustomer(int? id)
    {
        return "Delete Customer";
    }
    
    [HttpGet]
    public string ViewCustomer(int? id)
    {
        return "View Customer";
    }
    
    
}