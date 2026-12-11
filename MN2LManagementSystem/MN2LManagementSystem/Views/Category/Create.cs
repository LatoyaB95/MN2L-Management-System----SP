
@model MN2LManagementSystem.Models.Category

@{
    ViewData["Title"] = "Add Category";
}

< div class= "container py-4" >

    < h2 > Add Request Category</h2>

    <p class= "text-muted" > Enter the new category name.</p>

    <div class= "card shadow-sm border-0" >
        < div class= "card-body p-4" >

            < form asp - controller = "Categories" asp - action = "Create" method = "post" >

                @Html.AntiForgeryToken()

                < div asp - validation - summary = "ModelOnly"
                     class= "text-danger mb-3" >
                </ div >

                < div class= "mb-3" >

                    < label asp -for= "CategoryName" class= "form-label" >
                        Category Name
                    </ label >

                    < input asp -for= "CategoryName"
                           class= "form-control"
                           placeholder = "Enter category name" />

                    < span asp - validation -for= "CategoryName"
                          class= "text-danger" >
                    </ span >

                </ div >

                < div class= "d-flex gap-2" >

                    < button type = "submit" class= "btn btn-primary" >
                        Save Category
                    </ button >

                    < a asp - controller = "Categories"
                       asp - action = "Index"
                       class= "btn btn-secondary" >
                        Cancel
                    </ a >

                </ div >

            </ form >

        </ div >
    </ div >

</ div >

@section Scripts {
    @{
        await Html.RenderPartialAsync("_ValidationScriptsPartial");
    }
}
