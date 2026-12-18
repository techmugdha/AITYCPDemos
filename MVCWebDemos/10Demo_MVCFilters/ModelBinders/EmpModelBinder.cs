using _10Demo_MVCFilters.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace _10Demo_MVCFilters.ModelBinders
{
    public class EmpModelBinder:IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        { 
            Emp emp1 = new Emp();
            emp1.Id = Convert.ToInt32(bindingContext.ValueProvider.GetValue("Id").ToString());
            emp1.Name = bindingContext.ValueProvider.GetValue("Name").ToString();
            emp1.Address = bindingContext.ValueProvider.GetValue("Address").ToString();

            //Emp emp2 = new Emp();
            //emp2.Id = Convert.ToInt32(bindingContext.ValueProvider.GetValue("Id").ToString());
            //emp2.Name = bindingContext.ValueProvider.GetValue("Name").ToString();
            //emp2.Address = bindingContext.ValueProvider.GetValue("Address").ToString();

            List<Emp> lstEmp = new List<Emp>() { emp1};

            bindingContext.Result = ModelBindingResult.Success(lstEmp);

            return Task.CompletedTask;
        }
    }
}
