// Test rows on the patient form.
$(function () {
    $("#btnAddTest").on("click", function () {
        $.get("/Patients/AddNewTests", function (row) {
            $("#testContainer").append(row);
        });
    });
    $(document).on("click", ".btnRemoveTest", function () {
        $(this).closest(".test-entry").remove();
    });
});
