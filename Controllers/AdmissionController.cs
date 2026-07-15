using Microsoft.AspNetCore.Mvc;
using PVNR_VETERINARY.Helpers;
using PVNR_VETERINARY.Models;
using PVNR_VETERINARY.Services;


namespace PVNR_VETERINARY.Controllers
{
    public class AdmissionController : Controller
    {

        private readonly IAdmissionService _service;
        private readonly IWebHostEnvironment _environment;
        private readonly IIPAddressService _ipAddressService;
        private readonly IEmailService _emailservice;
        private readonly ISMSService _sMSService;
        private readonly ILogger<AdmissionController> _logger;
        public AdmissionController(IAdmissionService service,
            IWebHostEnvironment environment, IIPAddressService ipAddressService, IEmailService emailservice, ISMSService sMSService, ILogger<AdmissionController> logger)
        {
            _service = service;
            _environment = environment;
            _ipAddressService = ipAddressService;
            _emailservice = emailservice;
            _sMSService = sMSService;
            _logger = logger;
        }

        public IActionResult AdmissionPage()
        {
            // Last Date
            DateTime lastDate = new DateTime(2026, 07, 31);

            // Check Last Date
            if (DateTime.Now.Date > lastDate.Date)
            {
                TempData["ValidationError"] = "Last date for submission of online applications is over.";

                return RedirectToAction("HomePage", "Home");
            }

            return View("AdmissionPage");
        }

        [HttpPost]
        public async Task<IActionResult> GetCandidateAdmissionDetails(AdmissionModel model)
        {

            // Last Date
            DateTime lastDate = new DateTime(2026, 07, 31);

            // Check Last Date
            if (DateTime.Now.Date > lastDate.Date)
            {
                TempData["ValidationError"] = "Last date for submission of online applications is over.";

                return RedirectToAction("HomePage", "Home");
            }

            if (string.IsNullOrWhiteSpace(model.EAPCET_HALL_TIC_NO))
            {
                TempData["ValidationError"] = "Please Enter Hall Ticket Number";

                return View("AdmissionPage", model);
            }

            if (string.IsNullOrWhiteSpace(model.DOB))
            {
                TempData["ValidationError"] = "Please Select DOB";

                return View("AdmissionPage", model);
            }


            string hallticket = model.EAPCET_HALL_TIC_NO;
            string dob = model.DOB;

            if (!string.IsNullOrEmpty(hallticket.Trim()) &&
                    !string.IsNullOrEmpty(dob.Trim()))
            {
                var data = await _service.GetStudentAdmissionData(model.EAPCET_HALL_TIC_NO.Trim(), model.DOB.Trim());


                if (data == null)
                {
                    TempData["ValidationError"] = "No Data Found";
                    return View("AdmissionPage", model);
                }

                if (data.FLAG == "APPLICATION_SUBMITTED")
                {

                    TempData["ValidationError"] = "Your application has already been submitted. If you have not paid the fee, please proceed to the Payment section.";

                    return View("AdmissionPage", model);

                }
                if (data.FLAG == "NO_DETAILS_FOUND")
                {
                    TempData["ValidationError"] = "No Data Found";
                }
                if (data.FLAG != "NO_DETAILS_FOUND" && data.FLAG != "APPLICATION_SUBMITTED" && data.FLAG == null)
                {
                    // Bind full data to view
                    data.IsDataFound = true;
                    return View("AdmissionPage", data);
                }


                // Error message

            }

            return View("AdmissionPage", model);


        }

        [HttpPost]

        public async Task<IActionResult> InsertAdmission(AdmissionModel Admissionmodel)
        {
            try
            {
                var sw=System.Diagnostics.Stopwatch.StartNew();
                var validation = await _service.Validations(Admissionmodel);
                Console.Write("Validation :" +sw.ElapsedMilliseconds);
                if (validation != "valid")
                {
                    return Json(new
                    {
                        success = false,
                        message = validation
                    });
                }

                else
                {


                    string localIP = _ipAddressService.GetIPAddress();

                    // ViewBag.IPAddress = ipAddress;
                    string result =
                        await _service.InsertCandDetails(Admissionmodel, 1, localIP);



                    var halltic = Utility.Encrypt(Admissionmodel.EAPCET_HALL_TIC_NO);
                    var dob = Utility.Encrypt(Admissionmodel.DOB);


                    if (result == "LASTDATE_COMPLETED")
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Last date to Fill the application is completed."
                        });
                    }
                    // ======================================
                    // MOBILE EXISTS
                    // ======================================

                    if (result == "MOBILE_NO_EXISTS")
                    {
                        return Json(new
                        {
                            success = false,
                            message = "MOBILE_NO|Mobile Number already exists"
                        });
                    }

                    // ======================================
                    // EMAIL EXISTS
                    // ======================================

                    else if (result == "EMAIL_EXISTS")
                    {
                        return Json(new
                        {
                            success = false,
                            message = "EMAIL|Email already exists"
                        });
                    }

                    // ======================================
                    // EAPCET_HALL_TIC_NO_EXISTS
                    // ======================================
                    else if (result == "EAPCET_HALL_TIC_NO_EXISTS")
                    {
                        return Json(new
                        {
                            success = false,
                            message = "TG EAPCET HALLTICKET NUMBER already exists"
                        });
                    }

                    // ======================================
                    // AADHAR EXISTS
                    // ======================================

                    else if (result == "AADHAR_EXISTS")
                    {
                        return Json(new
                        {
                            success = false,
                            message = "AADHAR_NO|Aadhar Number already exists"
                        });
                    }


                    // ======================================
                    // UPDATED
                    // ======================================

                    else if (result == "UPDATED")
                    {
                        return Json(new
                        {
                            success = true,
                            redirectUrl = Url.Action("PaymentGateway", "PaymentPage")
                        });

                    }
                    // ======================================
                    // INSERTED
                    // ======================================
                    else if (result == "INSERTED")
                    {

                        try
                        {
                            // Send Email
                            await _emailservice.SendMail(
        Admissionmodel.EMAIL,
        Admissionmodel.CAND_NAME,
        "APPLICATION",
        "",
        "PVNR",
        "PVNR Application",
        "PVNRTVU"
    );
                            // Send SMS
                            await _sMSService.SendSMS(
               Admissionmodel.MOBILE_NO,
               "PVNR",
               Admissionmodel.CAND_NAME,
               "APPLICATION",
               "",
               "PVNR Application"
           );
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Email/SMS sending failed");
                        }
                        return Json(new
                        {

                            success = true,
                            redirectUrl = Url.Action("PaymentPage", "PaymentGateway",

                            new
                            {
                                hallticket = halltic,
                                dateofbirth = dob
                            }
                            )
                        });
                    }
                    else
                    {


                        return Json(new
                        {
                            success = false,
                            message = "Failed To Submit Application",
                            redirectUrl = Url.Action("Admission", "Admission")
                        });
                    }


                }
                return View("AdmissionPage", Admissionmodel);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    //message = ex.ToString()
                    message = "Failed To Submit Application"
                });

            }
        }



    }
}

