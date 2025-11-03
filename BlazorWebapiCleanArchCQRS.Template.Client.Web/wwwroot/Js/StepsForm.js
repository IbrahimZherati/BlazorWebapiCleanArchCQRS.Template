function Move(currentPage , scroll = true) {
    steps = document.querySelectorAll(".step-multi-form");
    stephs = document.querySelectorAll(".step-multi-form-h");
    stephs.forEach(step => step.classList.add("hidden"));
    stephs[currentPage-1].classList.remove("hidden")
    if(scroll)
    document.getElementById("stepsform").scrollIntoView();
}
function CheckValidationButton(currentPage)
{
    forms = document.querySelectorAll(".step-multi-form form");
    forms[currentPage-1].requestSubmit();

}