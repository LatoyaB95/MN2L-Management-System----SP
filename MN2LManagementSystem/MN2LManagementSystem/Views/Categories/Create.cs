using System.Reflection.Emit;
using System.Runtime.Intrinsics.Arm;
using System.Threading.Channels;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;
using static System.Collections.Specialized.BitVector32;

@model MN2LManagementSystem.Models.Category

@{
    ViewData["Title"] = "Add Category";
}

< h1 > Add Category </ h1 >

< hr />

< form asp - action = "Create" method = "post" class= "col-md-6" >

    < div asp - validation - summary = "ModelOnly"
         class= "text-danger" >
    </ div >

    < div class= "mb-3" >
        < label asp -for= "CategoryName"
               class= "form-label" ></ label >

        < input asp -for= "CategoryName"
               class= "form-control"
               placeholder = "Enter category name" />

        < span asp - validation -for= "CategoryName"
              class= "text-danger" >
        </ span >
    </ div >

    < button type = "submit" class= "btn btn-primary" >
        Save Category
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