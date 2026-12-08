using System.Reflection.Emit;
using System.Threading.Channels;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;
using static System.Collections.Specialized.BitVector32;

@model MN2LManagementSystem.Models.Category

@{
    ViewData["Title"] = "Edit Category";
}

< h1 > Edit Category </ h1 >

< hr />

< form asp - action = "Edit"
      asp - route - id = "@Model.CategoryId"
      method = "post"
      class= "col-md-6" >

    < input type = "hidden" asp -for= "CategoryId" />

    < div asp - validation - summary = "ModelOnly"
         class= "text-danger" >
    </ div >

    < div class= "mb-3" >
        < label asp -for= "CategoryName"
               class= "form-label" ></ label >

        < input asp -for= "CategoryName"
               class= "form-control" />

        < span asp - validation -for= "CategoryName"
              class= "text-danger" >
        </ span >
    </ div >

    < div class= "mb-3" >
        < label class= "form-label" > Status </ label >

        < input class= "form-control"
               value = "@(Model.IsActive ? "Active" : "Inactive")"
               readonly />
    </div>

    <button type="submit" class= "btn btn-primary" >
        Update Category
    </ button >

    < a asp - action = "Index" class= "btn btn-secondary" >
        Cancel
    </ a >

</ form >

@section Scripts {
    @{
        await Html.RenderPartialAsync("_ValidationScriptsPartial");
    }
}