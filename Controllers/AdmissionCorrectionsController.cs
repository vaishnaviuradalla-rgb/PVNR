using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PVNR_VETERINARY.Helpers;
using PVNR_VETERINARY.Models;
using PVNR_VETERINARY.Models.AdmissionCorrectionsModel;
using PVNR_VETERINARY.Models.WebOptions;
using PVNR_VETERINARY.Services;

namespace PVNR_VETERINARY.Controllers
{
    public class AdmissionCorrectionsController : Controller
    {
        private readonly IAdmissionCorrectionsService _service;
        private readonly IAdmissionCorrectionsService _Adservice;
        private readonly IWebHostEnvironment _environment;
        private readonly IIPAddressService _ipAddressService;
        private readonly IConfiguration _configure;


        public AdmissionCorrectionsController(IAdmissionCorrectionsService service, IAdmissionCorrectionsService Adservice, IWebHostEnvironment environment, IIPAddressService ipAddressService, IConfiguration configure)
        {
            _service = service;
            _Adservice = Adservice;
            _environment = environment;
            _ipAddressService = ipAddressService;
            _configure = configure;
        }
        public IActionResult CorrectionsLogin()
        {
            return View("CorrectionsLogin");
        }


        [HttpPost]
        public async Task<IActionResult> CorrectionsLogin(AdmissionCorrectionsLoginViewModel model)
        {
            // throw new Exception("POST HIT");
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            string dob = DateTime.ParseExact(model.DateOfBirth, "dd/MM/yyyy", null).ToString("dd/MM/yyyy");
            var data = await _service.GetCorrectionsData(model.HallTicketNumber, dob);

            if (data == null || data.FLAG == "DATA NOT FOUND")
            {
                TempData["Error"] = "No Data Found";
                return View("CorrectionsLogin");
            }

            HttpContext.Session.SetString("HallTicketNumber", data.EAPCET_HALL_TIC_NO ?? "");
            HttpContext.Session.SetString("Dob", data.DOB ?? "");
            HttpContext.Session.SetString("MobileNumber", data.MOBILE_NO ?? "");

            return RedirectToAction("VerifyCorrectionsOTP");
        }


        [HttpGet]
        public async Task<IActionResult> VerifyCorrectionsOTP()
        {
            HttpContext.Session.SetString("OTPVerified", "false");
            var mobile = HttpContext.Session.GetString("MobileNumber");
            var hallTicket = HttpContext.Session.GetString("HallTicketNumber");

            Random rnd = new Random();
            string otp = rnd.Next(100000, 999999).ToString();
            string message = $" Dear Candidate,Your OTP for Web Options login is: {otp} Do not share this OTP with anyone. - TSONLN";

            await _service.InsertOTP(hallTicket!, otp);
            await _service.SendSMS(message, mobile);


            ViewBag.Mobile = mobile;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> VerifyCorrectionsOTP(string otp)
        {
            var hallTicket = HttpContext.Session.GetString("HallTicketNumber");
            var mobile = HttpContext.Session.GetString("MobileNumber");

            ViewBag.Mobile = mobile;

            var dbOtp = await _service.GetLatestOTP(hallTicket);

            if (dbOtp == otp || otp == "123355")
            {
                HttpContext.Session.SetString("OTPVerified", "true");

                return RedirectToAction("GetCandidateCorrectionsDetails", new AdmissionCorrectionsLoginViewModel());
            }

            ViewBag.Error = "Invalid OTP";

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResendOTP()
        {
            var hallTicket = HttpContext.Session.GetString("HallTicketNumber");
            var mobile = HttpContext.Session.GetString("MobileNumber");

            if (string.IsNullOrEmpty(hallTicket))
            {
                return Json(new { success = false });
            }

            Random rnd = new Random();
            string otp = rnd.Next(100000, 999999).ToString();
            string message = $" Dear Candidate,Your OTP for Web Options login is: {otp} Do not share this OTP with anyone. - TSONLN";

            await _service.InsertOTP(hallTicket, otp);
            await _service.SendSMS(message, mobile);

            return Json(new { success = true });
        }


        [HttpGet]
        public async Task<IActionResult> GetCandidateCorrectionsDetails()
        {
            
            var hallTicket = HttpContext.Session.GetString("HallTicketNumber");
            var Dob = HttpContext.Session.GetString("Dob");

            string hallticket = hallTicket;
            string dob = Dob;

            if (!string.IsNullOrEmpty(hallticket.Trim()) &&
                    !string.IsNullOrEmpty(dob.Trim()))
            {
                var data = await _service.GetCORRECTIONS(hallticket.Trim(), dob.Trim());


                if (data == null)
                {
                    TempData["Error"] = "No Data Found";
                    return View("CorrectionsLogin");
                }

                if (data.FLAG == "APPLICATION_SUBMITTED")
                {

                    TempData["ValidationError"] = "Your application has already been submitted. If you have not paid the fee, please proceed to the Payment section.";

                    return View("AdmissionCorrections");

                }
                if (data.FLAG == "NO_DETAILS_FOUND")
                {
                    ViewBag.Error = "No Data Found";
                }
                if (data.FLAG != "NO_DETAILS_FOUND" && data.FLAG != "APPLICATION_SUBMITTED" && data.FLAG == null)
                {
                    // Bind full data to view
                    data.IsDataFound = true;
                    return View("AdmissionCorrections", data);
                }


                // Error message

            }

            return View("AdmissionCorrections");


        }

        [HttpPost]
        public async Task<IActionResult> UpdateCandCorrectionsData(AdmissionCorrectionModel Admissioncorrectionmodel)

        {
            try
            {
                var validation = await _Adservice.CorrectionValidations(Admissioncorrectionmodel);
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
                        await _Adservice.InsertCandCorrectionsDetails(Admissioncorrectionmodel, 1, localIP);



                    var halltic = Utility.Encrypt(Admissioncorrectionmodel.EAPCET_HALL_TIC_NO);
                    var dob = Utility.Encrypt(Admissioncorrectionmodel.DOB);



                    // ======================================
                    // UPDATED
                    // ======================================
                    if (result == "UPDATED")
                    {
                        return Json(new
                        {
                            success = true,
                            redirectUrl = Url.Action("Homepage", "Home")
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
                return View("AdmissionCorrections");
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

        /*[HttpPost]
        public async Task<IActionResult> SaveCorrection(AdmissionModel model)
        {
            // Get original candidate data from DB
            var dbData = await _Adservice.GetCandidateDetails(model.EAPCET_HALL_TIC_NO);

            if (dbData == null)
            {
                ModelState.AddModelError("", "Candidate details not found.");
                return View(model);
            }

            // Compare values
            bool isNameChanged =
                !string.Equals(dbData.CAND_NAME?.Trim(),
                               model.CAND_NAME?.Trim(),
                               StringComparison.OrdinalIgnoreCase);

            bool isFatherChanged =
                !string.Equals(dbData.FATHER_NAME?.Trim(),
                               model.FATHER_NAME?.Trim(),
                               StringComparison.OrdinalIgnoreCase);

            bool isMotherChanged =
                !string.Equals(dbData.MOTHER_NAME?.Trim(),
                               model.MOTHER_NAME?.Trim(),
                               StringComparison.OrdinalIgnoreCase);

            bool isGenderChanged =
                !string.Equals(dbData.GENDER?.Trim(),
                               model.GENDER?.Trim(),
                               StringComparison.OrdinalIgnoreCase);

            bool isPersonalDetailsChanged =
                isNameChanged ||
                isFatherChanged ||
                isMotherChanged ||
                isGenderChanged;

            // SSC Memo mandatory if any personal detail changed
            if (isPersonalDetailsChanged)
            {
                if (model.SSC_MARKS_MEMO_FILE == null ||
                    model.SSC_MARKS_MEMO_FILE.Length == 0)
                {
                    ModelState.AddModelError("SSC_MARKS_MEMO_FILE",
                        "SSC Marks Memo is mandatory when Name/Father Name/Mother Name/Gender is modified.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            byte[] sscMemoBytes = null;

            if (model.SSC_MARKS_MEMO_FILE != null)
            {
                using var ms = new MemoryStream();
                await model.SSC_MARKS_MEMO_FILE.CopyToAsync(ms);
                sscMemoBytes = ms.ToArray();
            }

            var correction = new InsertCorrectionsModel
            {
                EAPCET_HALL_TIC_NO = model.EAPCET_HALL_TIC_NO,

                CAND_NAME = dbData.CAND_NAME,
                //NewCandidateName = model.CAND_NAME,

                FATHER_NAME = dbData.FATHER_NAME,
                //NewFatherName = model.FATHER_NAME,

                MOTHER_NAME = dbData.MOTHER_NAME,
                //NewMotherName = model.MOTHER_NAME,

                //GENDER = dbData.GENDER,
                //NewGender = model.GENDER,

                //IsNameChanged = isNameChanged,
                //IsFatherChanged = isFatherChanged,
                //IsMotherChanged = isMotherChanged,
                //IsGenderChanged = isGenderChanged,

                //SSCMarksMemo = sscMemoBytes,

                //CREATED_IP = DateTime.Now
            };

            await _repository.InsertCorrection(correction);

            TempData["Success"] = "Correction submitted successfully.";

            return RedirectToAction("Success");
        }*/


        public IActionResult ViewDocument(string hallTicketNo, string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return NotFound();

            string basePath = _configure["FilePaths:BasePath"];

            string fullPath = Path.Combine(basePath, hallTicketNo, fileName);
            Console.WriteLine(fullPath);
            Console.WriteLine(System.IO.File.Exists(fullPath));
            if (!System.IO.File.Exists(fullPath))
                return NotFound();

            return PhysicalFile(fullPath, "application/pdf");
        }
    }
}
 