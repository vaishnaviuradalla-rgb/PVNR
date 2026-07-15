
    function onlyNumbers(e) {
        var code = e.which ? e.which : e.keyCode;

        if (code >= 48 && code <= 57) {
            return true;
        }
        return false;
    }

    function validateMobile() {

        var mobile = document.getElementById("mobileNo").value;
        var error = document.getElementById("mobileError");

        mobile = mobile.replace(/[^0-9]/g, '');
        document.getElementById("mobileNo").value = mobile;

        if (mobile.length == 0) {
            error.innerHTML = "";
        }
        else if (mobile.length != 10) {
            error.innerHTML = "Please Enter Correct Mobile Number";
        }
        else {
            error.innerHTML = "";
        }
    }





    function toggleScouts() {

        var val = document.getElementById("ddlScouts").value;

        if (val == "YES")
            document.getElementById("trScouts").style.display = "";
        else
            document.getElementById("trScouts").style.display = "none";
    }

    function validatePDF() {

        var fileInput = document.getElementById("pdfFile");
        var error = document.getElementById("fileError");

        error.innerHTML = "";

        if (fileInput.files.length == 0)
            return;

        var file = fileInput.files[0];
        var ext = file.name.split('.').pop().toLowerCase();

        if (ext != "pdf") {
            error.innerHTML = "Please upload PDF file only";
            fileInput.value = "";
            return;
        }

        if (file.size > 1048576) {
            error.innerHTML = "File size must be less than or equal to 1MB";
            fileInput.value = "";
            return;
        }

        if (file.size < 5120) {
            error.innerHTML = "File size must be greater than 5KB";
            fileInput.value = "";
            return;
        }
    }

    window.onload = function () {
       togglePHSection();
    };


    function toggleFarmerQuota() {

        var val = document.getElementById("ddlFarmer").value;

        var form1 = document.getElementById("FARMER_FORM_1_FILE");
        var form2 = document.getElementById("FARMER_FORM_2_FILE");
        var pattadar = document.getElementById("PAATTADAR_PASS_BOOK_1B_FILE");

        if (val == "YES") {

            document.getElementById("trForm1").style.display = "";
            document.getElementById("trForm2").style.display = "";
            document.getElementById("trPattadar").style.display = "";

            document.getElementById("farmerNote").style.display = "block";

            form1.required = true;
            form2.required = true;
            pattadar.required = true;
        }
        else {

            document.getElementById("trForm1").style.display = "none";
            document.getElementById("trForm2").style.display = "none";
            document.getElementById("trPattadar").style.display = "none";

            document.getElementById("farmerNote").style.display = "none";

            form1.required = false;
            form2.required = false;
            pattadar.required = false;

            form1.value = "";
            form2.value = "";
            pattadar.value = "";
        }
    }

    function validateFarmerPDF(fileInput, errorId) {

        var error = document.getElementById(errorId);
        error.innerHTML = "";

        if (fileInput.files.length == 0)
            return;

        var file = fileInput.files[0];
        var ext = file.name.split('.').pop().toLowerCase();

        if (ext != "pdf") {
            error.innerHTML = "Please upload PDF file only";
            fileInput.value = "";
            return;
        }

        if (file.size > 1048576) {
            error.innerHTML = "File size must be less than or equal to 1MB";
            fileInput.value = "";
            return;
        }

        if (file.size < 5120) {
            error.innerHTML = "File size must be greater than 5KB";
            fileInput.value = "";
            return;
        }
    }

     function validateEducationalPDF(fileInput, errorId) {

        var error = document.getElementById(errorId);
        error.innerHTML = "";

        if (fileInput.files.length == 0)
            return;

        var file = fileInput.files[0];
        var ext = file.name.split('.').pop().toLowerCase();

        if (ext != "pdf") {
            error.innerHTML = "Please upload PDF file only";
            fileInput.value = "";
            return;
        }

        if (file.size > 3145728) {
            error.innerHTML = "File size must be less than or equal to 3MB";
            fileInput.value = "";
            return;
        }

        if (file.size < 5120) {
            error.innerHTML = "File size must be greater than 5KB";
            fileInput.value = "";
            return;
        }
    }



    function toggleDeclaration() {

        var val = document.getElementById("ddlGrievance").value;

        if (val == "NO") {

            document.getElementById("trDeclaration").style.display = "";

            document.getElementById("chkDeclarationGrievance").required = true;
        }
        else {

            document.getElementById("trDeclaration").style.display = "none";

            document.getElementById("chkDeclarationGrievance").checked = false;

            document.getElementById("chkDeclarationGrievance").required = false;
        }
    }


    

     function checkEligibility() {

         var val = $("#ddlDisability").val();

         var submitBtn = $("#btnSubmit");

         // =========================
         // IF NO
         // =========================
         if (val == "NO") {

             submitBtn.prop("disabled", true);

             submitBtn.css({
                 "opacity": "0.5",
                 "cursor": "not-allowed"
             });

             // Delay alert slightly
             setTimeout(function () {

                Swal.fire("You are not eligible to apply for B.V.Sc & A.H of PVNR TVU for @currentYear-@(currentYear + 1)");

             }, 100);

         }

         // =========================
         // IF YES
         // =========================
         else {

             submitBtn.prop("disabled", false);

             submitBtn.css({
                 "opacity": "1",
                 "cursor": "pointer"
             });
         }
     }

    $(function () {

        $("#dob").datepicker({

            changeMonth: true,
            changeYear: true,

            yearRange: "1900:2009",

            dateFormat: "dd/mm/yy",

            maxDate: new Date(2009, 11, 31)

        });

    });


    document.addEventListener("DOMContentLoaded", function () {

        var category = '@Model?.CATEGORY_NAME';

        if (!category) return;

        category = category.trim().toUpperCase();

        // =====================================
        // CONTROLS
        // =====================================

        var txt =
            document.getElementById("txtCaste");

        var ddl =
            document.getElementById("ddlCaste");

        var hidden =
            document.getElementById("hdnCategory");

        var trCasteCertificate =
            document.getElementById("trCasteCertificate");

        var trUploadCertificate =
            document.getElementById("trUploadCertificate");
        var divcastefrom=document.getElementById("castefrom");
        var divEWS=document.getElementById("divEWS");


        var trEwsOption =
            document.getElementById("trEwsOption");

        var trEwsCertificate =
            document.getElementById("trEwsCertificate");

        var ddlEws =
            document.getElementById("ddlEws");

       
       

        // =====================================
        // DROPDOWN CHANGE
        // =====================================

        ddl.addEventListener("change", function () {

            txt.value = this.value;
            hidden.value = this.value;

        });

        // =====================================
        // OC CATEGORY FLOW
        // =====================================

        if (category === "OC") {

            // Hide caste certificate
            trCasteCertificate.style.display = "none";
            trUploadCertificate.style.display = "none";
            divcastefrom.style.display = "none";
            divEWS.style.display = "";

            // Show EWS dropdown
            trEwsOption.style.display = "";

            // Show/Hide EWS certificate row
            if (ddlEws.value === "YES") {

                trEwsCertificate.style.display = "";

            }
            else {

                trEwsCertificate.style.display = "none";

            }

        }

        // =====================================
        // REMAINING CASTES
        // =====================================

        else {

            // Show caste certificate row
            trCasteCertificate.style.display = "";
            trUploadCertificate.style.display = "";
            divcastefrom.style.display = "";
            divEWS.style.display = "none";

            // Hide EWS rows
            trEwsOption.style.display = "none";

            trEwsCertificate.style.display = "none";

        }

        // =====================================
        // EWS DROPDOWN CHANGE
        // =====================================

        ddlEws.addEventListener("change", function () {

            if (this.value === "YES") {

                trEwsCertificate.style.display = "";

            }
            else {

                trEwsCertificate.style.display = "none";

            }

        });

    });



    document.addEventListener("DOMContentLoaded", function () {

        var ddlEws =
            document.getElementById("EWS");

        var EWSfrom =
            document.getElementById("EWSfrom");

        var trEwsCertificate =
            document.getElementById("trEwsCertificate");

        var trUploadEWS =
            document.getElementById("trUploadEWS");

        function toggleEWSFields() {

            if (ddlEws.value.toUpperCase() === "YES") {

                // SHOW
                EWSfrom.style.display = "";

                trEwsCertificate.style.display = "";

                trUploadEWS.style.display = "";

            }
            else {

                // HIDE
                EWSfrom.style.display = "none";

                trEwsCertificate.style.display = "none";

                trUploadEWS.style.display = "none";


            }

        }

        // DROPDOWN CHANGE
        ddlEws.addEventListener("change", function () {

            clearEWSFields();
            toggleEWSFields();

        });

        // INITIAL LOAD
        toggleEWSFields();


             function clearEWSFields() {

        // Clear Sadarem Number
        $("input[name='EWS_NUMBER']").val("");

        // Clear File Upload
        $("input[name='EWS_CERTIFICATE_FILE']").val("");
        // Clear File Upload

          $("input[name='EWS_CATEGORY_TYPE']").val("");

    }

    });



    $(document).ready(function () {

        // Initial Page Load
        togglePHSection();

        // PH Dropdown Change
        $("#ddlPH").change(function () {

            togglePHSection();

        });

        // Course Radio Button Change
        $("input[name='COURSE_ID']").change(function () {


            $("#ddlDisability").val("");
            var submitBtn = $("#btnSubmit");

    submitBtn.prop("disabled", false);

    submitBtn.css({
        "opacity": "1",
        "cursor": "pointer"
    });
            togglePHSection();

        });

    });


    function togglePHSection() {


        // PH Dropdown Value
        var phValue = $("#ddlPH").val();

        // Selected Course Radio Button Value
        var courseId = $("input[name='COURSE_ID']:checked").val();



        // =========================================
        // COURSE BASED ELIGIBILITY LOGIC
        // =========================================

        // -----------------------------------------
        // B.V.Sc & A.H
        // -----------------------------------------
        if (courseId == "1") {

            $("#eligibilitySection").show();
             Swal.fire(
                "Note: For admission into B.V.Sc. & A.H., a candidate must have passed in each of the subjects of English, Physics, Chemistry, and Biology and obtained 50% marks in the aggregate of these subjects in the qualifying examination. In respect of candidates belonging to Scheduled Castes/Scheduled Tribes and Persons with Disabilities (PwD) (differently abled), it shall be 5% less than that prescribed for the general category (i.e. 47.5%)."
            );
            var val = $("#ddlDisability").val();

        }

        // -----------------------------------------
        // B.F.Sc
        // -----------------------------------------
        else if (courseId == "2") {

            $("#eligibilitySection").hide();
              var submitBtn = $("#btnSubmit");
             submitBtn.prop("disabled", false);

            submitBtn.css({
                "opacity": "1",
                "cursor": "pointer"
            });

        }

        // -----------------------------------------
        // BOTH
        // -----------------------------------------
        else if (courseId == "3") {

            $("#eligibilitySection").show();

            Swal.fire(
                "Note: For admission into B.V.Sc. & A.H., a candidate must have passed in each of the subjects of English, Physics, Chemistry, and Biology and obtained 50% marks in the aggregate of these subjects in the qualifying examination. In respect of candidates belonging to Scheduled Castes/Scheduled Tribes and Persons with Disabilities (PwD) (differently abled), it shall be 5% less than that prescribed for the general category (i.e. 47.5%)."
            );

        }

        // =========================================
        // PH = YES
        // =========================================

        if (phValue == "YES") {

            // Show Sadarem Fields
            $("#trPH").show();

            $("#trPHSadaremFile").show();

        }
        else {

            // Hide Sadarem Fields
            $("#trPH").hide();

            $("#trPHSadaremFile").hide();

            // Hide Eligibility Declaration
            $("#eligibilitySection").hide();

            // Clear Sadarem Number
            $("#trPH").find("input").val("");

            $("#ddlDisability").val("");
            clearPHFields();

             var submitBtn = $("#btnSubmit");
             submitBtn.prop("disabled", false);

            submitBtn.css({
                "opacity": "1",
                "cursor": "pointer"
            });
            return;
        }
    }

     function clearPHFields() {

        // Clear Sadarem Number
        $("input[name='PH_CERTIFICATE_NO']").val("");

        // Clear File Upload
        $("input[name='SADAREM_CERTIFICATE_FILE']").val("");
        // Clear File Upload

          $("input[name='CHECK_ELIGIBILITY_DISABILITY']").val("");

    }



    $("#btnSubmit").click(function (e) {

        e.preventDefault();

        $(this).blur();

        $("#btnSubmit").prop("disabled", true);

        Swal.fire({
            title: 'Please wait...',
            text: 'Submitting application',
            allowOutsideClick: false,
            didOpen: () => {
                Swal.showLoading();
            }
        });

        var form = $("#admissionForm")[0];

        var data = new FormData(form);

        $.ajax({

            url: '../Admission/InsertAdmission',

            type: 'POST',

            data: data,

            processData: false,

            contentType: false,

            success: function (response) {

                $("#btnSubmit").prop("disabled", false);

                Swal.close();

                if (response.success == false) {

                    var fieldId = "";

                    var message = response.message;

                    if (response.message.includes('|')) {

                        var parts = response.message.split('|');

                        fieldId = parts[0];

                        message = parts[1];
                    }

                    Swal.fire({
                        icon: 'warning',
                        title: 'Required',
                        text: message,
                        allowOutsideClick: false
                    }).then(() => {

                        $("#btnSubmit").blur();

                        if (fieldId != "") {

                            setTimeout(function () {

                                var field =
                                    document.getElementById(fieldId);

                                if (field) {

                                    field.focus();

                                    field.scrollIntoView({
                                        behavior: 'smooth',
                                        block: 'center'
                                    });

                                    field.style.border =
                                        "2px solid red";

                                    field.addEventListener(
                                        'input',
                                        function () {

                                            field.style.border = "";

                                        });

                                    field.addEventListener(
                                        'change',
                                        function () {

                                            field.style.border = "";

                                        });
                                }

                            }, 300);
                        }

                    });

                    return false;
                }

                else {

                    Swal.fire({
                        icon: 'success',
                        title: 'Success',
                        text: 'Submitted Successfully'
                    }).then(() => {

                        window.location.href =
                            response.redirectUrl;

                    });
                }
            },

            error: function () {

                $("#btnSubmit").prop("disabled", false);

                Swal.close();

                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'Something went wrong'
                });
            }
        });
    });


    function ValidateFile(input) {

        if (input.files.length === 0)
            return true;

        var file = input.files[0];

        // PDF validation
        var extension = file.name.split('.').pop().toLowerCase();

        if (extension !== "pdf") {
            Swal.fire("Only PDF files are allowed");
            input.value = "";
            return false;
        }

        // Minimum size: 5 KB
        if (file.size < 5120) {
            Swal.fire("File size must be greater than 5 KB");
            input.value = "";
            return false;
        }

        // Maximum size: 1 MB
        if (file.size > 1048576) {
            Swal.fire("File size must not exceed 1 MB");
            input.value = "";
            return false;
        }

        return true;
    }

    @* Educational Files *@

        function ValidateEDUFile(input) {

        if (input.files.length === 0)
            return;

        var file = input.files[0];

        var extension = file.name.split('.').pop().toLowerCase();

        if (extension !== "pdf") {
            Swal.fire("Only PDF files are allowed");
            input.value = null;
            return;
        }

        if (file.size < 5120) {
            Swal.fire("File size must be greater than 5 KB");
            input.value = null;
            return;
        }

        if (file.size > 3145728) {
            Swal.fire("File size must not exceed 3 MB");
            input.value = null;
            return;
        }
    }
