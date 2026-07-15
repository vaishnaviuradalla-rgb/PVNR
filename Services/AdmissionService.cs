using DocumentFormat.OpenXml.Packaging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PVNR_VETERINARY.Helpers;
using PVNR_VETERINARY.Models;
using PVNR_VETERINARY.Repos;
using System.Data;
using System.Text.Json;
using System.Xml.Linq;
using static PVNR_VETERINARY.Middleware.CustomExceptions;

namespace PVNR_VETERINARY.Services
{
    public class AdmissionService : IAdmissionService
    {
        private readonly IAdmissionRepo _repo;
        private readonly ILogger<AdmissionService> _logger;
        private readonly IConfiguration _configure;
        private readonly IEmailService _emailService;
        private readonly ISMSService _smsService;

        public AdmissionService(IAdmissionRepo repo, ILogger<AdmissionService> logger, IConfiguration configure,IEmailService emailService, ISMSService smsService)
        {
            _repo = repo;
            _logger = logger;
            _configure = configure;
            _emailService = emailService;
            _smsService = smsService;
        }
        public async Task<AdmissionModel> GetStudentAdmissionData(string hallTicket, string dob)
        {
            try
            {
                return await _repo.GetStudentAdmissionData(hallTicket, dob);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in service layer while fetching admission data");
                throw;
            }
        }

        public async Task<string> InsertAdmissionData(InsertAdmissionModel insertmodel)
        {
            return await _repo.InsertAdmissionData(insertmodel);
        }

        

        #region Validations
        public async Task<string> Validations(AdmissionModel Admissionmodel)
        {
            try
            {
                #region Validations
                var castecertificate = Admissionmodel.CASTE_CERTIFICATE_FILE;
                var EWScertificate = Admissionmodel.EWS_CERTIFICATE_FILE;

                var file1 = Admissionmodel.FARMER_FORM_1_FILE;
                var file2 = Admissionmodel.FARMER_FORM_2_FILE;
                var qualexamfile = Admissionmodel.QUAL_EXAM_CERTIFICATE_FILE;
                var pattadar = Admissionmodel.PAATTADAR_PASS_BOOK_1B_FILE;
                var sscmarksmemo = Admissionmodel.SSC_MARKS_MEMO_FILE;
                var sadaremfile = Admissionmodel.SADAREM_CERTIFICATE_FILE;

                var education_I_XII = Admissionmodel.EDUCATIONAL_CERTIFICATE_I_XII_FILE;
                var transfer_cert = Admissionmodel.TRANSFER_CERTIFICATE_FILE;
                var residence = Admissionmodel.RESIDENCE_CERTIFICATE_FILE;
                var eapcet_rankcard = Admissionmodel.EAPCET_RANKCARD_CERTIFICATE_FILE;

                var ncc_cert = Admissionmodel.NCC_CERTIFICATE_FILE;
                var cap_cert = Admissionmodel.CAP_CERTIFICATE_FILE;
                var sports_cert = Admissionmodel.SPORTS_CERTIFICATE_FILE;

                if (!ValidationHelper.IsValidMobile(Admissionmodel.MOBILE_NO))
                {
                    return "MOBILE_NO|Please Enter Valid Mobile Number";
                }

                if (!ValidationHelper.IsValidEmail(Admissionmodel.EMAIL))
                {
                    return "EMAIL|Please Enter Valid Email";
                }

                if (!ValidationHelper.IsValidAddress(Admissionmodel.ADDRESS))
                {
                    return "ADDRESS|Please Enter Valid Address";
                }


                if (!ValidationHelper.IsPdfFile(sscmarksmemo))
                    {
                        return "SSC_MARKS_MEMO_FILE|Please upload SSC Marks Memo";
                    }
                
               

                if (Admissionmodel.CATEGORY_NAME != "OC")
                {
                    if (!ValidationHelper.IsDropdownSelected(Admissionmodel.CASTE_CATEGORY_TYPE))
                    {

                        return "CASTE_CATEGORY_TYPE|Please select Caste Certificate Taken From";

                    }
                    if (!ValidationHelper.IsAlphaNumeric(Admissionmodel.CASTE_CERT_NO))
                    {

                        return "CASTE_CERT_NO|Please Enter Caste Certificate Number";
                    }
                   
                        if (!ValidationHelper.IsPdfFile(castecertificate))
                        {
                            return "CASTE_CERTIFICATE_FILE|Please upload Caste Certificate";
                        }
                    
                }

                if (Admissionmodel.CATEGORY_NAME == "OC" && Admissionmodel.EWS.ToUpper() == "YES")
                {
                    if (!ValidationHelper.IsDropdownSelected(Admissionmodel.EWS_CATEGORY_TYPE))
                    {

                        return "EWS_CATEGORY_TYPE|Please select EWS Certificate Taken From";

                    }
                    if (!ValidationHelper.IsAlphaNumeric(Admissionmodel.EWS_NUMBER))
                    {

                        return "EWS_NUMBER|Please Enter EWS Certificate Number";
                    }
                   
                        if (!ValidationHelper.IsPdfFile(EWScertificate))
                        {
                             return "EWS_CERTIFICATE_FILE|Please upload EWS Certificate";
                        }
                    
                }

                if (Admissionmodel.NCC == "YES")
                {
                    if (ncc_cert == null)
                    {
                        return "NCC_CERTIFICATE_FILE|Please upload NCC Certificate";
                    }

                    if (!ValidationHelper.IsPdfFile(
                            ncc_cert))
                    {
                        return "NCC_CERTIFICATE_FILE|Only PDF files are allowed";
                    }
                }

                if (Admissionmodel.CAP == "YES")
                {
                    if (cap_cert == null)
                    {
                        return "CAP_CERTIFICATE_FILE|Please upload CAP Certificate";
                    }
                    if (!ValidationHelper.IsPdfFile(
                            cap_cert))
                    {
                        return "CAP_CERTIFICATE_FILE|Only PDF files are allowed";
                    }
                }

                if (Admissionmodel.SP_GAMES == "YES")
                {
                    if (sports_cert == null)
                    {
                        return "SPORTS_CERTIFICATE_FILE|Please upload Sports Certificate";
                    }
                    if (!ValidationHelper.IsPdfFile(
                            sports_cert))
                    {
                        return "SPORTS_CERTIFICATE_FILE|Only PDF files are allowed";
                    }
                }
                if (Admissionmodel.PH == "YES")
                {
                    if (!ValidationHelper.IsAlphaNumeric(Admissionmodel.PH_CERTIFICATE_NO!))
                    {
                        return "PH_CERTIFICATE_NO|Please Enter Sadarem Number";
                    }
                   
                        if (!ValidationHelper.IsPdfFile(sadaremfile))
                        {
                            return "SADAREM_CERTIFICATE_FILE|Please upload Sadarem Certificate File";
                        }
                    
                }

                

                if (!ValidationHelper.IsValidCourse(Admissionmodel.COURSE_ID))
                {
                    return "COURSE_ID|Please select Apply For";
                }

                if (Admissionmodel.PH == "YES" &&
                     (Admissionmodel.COURSE_ID == 1 || Admissionmodel.COURSE_ID == 3))
                {
                    if (!ValidationHelper.IsDropdownSelected(
                            Admissionmodel.CHECK_ELIGIBILITY_DISABILITY))
                    {
                        return "ddlDisability|Please select Suffering Disability";
                    }
                }

               
                    if (!ValidationHelper.IsPdfFile(
                            Admissionmodel.EDUCATIONAL_CERTIFICATE_I_XII_FILE))
                    {

                        return "EDUCATIONAL_CERTIFICATE_I_XII_FILE|Please upload Educational Certificates from Class 1 to Class 12";

                    }
                

                    if (!ValidationHelper.IsPdfFile(
                            Admissionmodel.TRANSFER_CERTIFICATE_FILE))
                    {
                        return "TRANSFER_CERTIFICATE_FILE|Please upload Transfer Certificate";
                    }
          
                if (Admissionmodel.CAND_LOCAL_AREA_NAME.ToUpper() == "UNRESERVED")
                {
                   
                        if (!ValidationHelper.IsPdfFile(
                                Admissionmodel.RESIDENCE_CERTIFICATE_FILE))
                        {
                            return "RESIDENCE_CERTIFICATE_FILE|Please upload Residence Certificate";

                        }
                    
                }
               



                
                    if (!ValidationHelper.IsPdfFile(
                            Admissionmodel.EAPCET_RANKCARD_CERTIFICATE_FILE))
                    {

                        return "EAPCET_RANKCARD_CERTIFICATE_FILE|Please upload EAPCET Rank Card Certificate";


                    }
            


                if (!ValidationHelper.IsValidPercentage(Convert.ToDouble(Admissionmodel.QUAL_EXAM_MARKS_PERCENTAGE)))
                {
                    return "QUAL_EXAM_MARKS_PERCENTAGE|Please Enter Qual Exam Percentage between 1 to 100";

                }
                // ==========================================
                // B.V.Sc & A.H
                // COURSE_ID = 1
                // ==========================================

                if (Admissionmodel.COURSE_ID == 1)
                {
                    // ==========================
                    // SC / ST / PH
                    // Minimum 47.5
                    // ==========================

                    if (Admissionmodel.CATEGORY_NAME.StartsWith("SC") ||
                        Admissionmodel.CATEGORY_NAME.StartsWith("ST") ||
                        Admissionmodel.PH == "YES")
                    {
                        if (Admissionmodel.QUAL_EXAM_MARKS_PERCENTAGE < 47.5)
                        {
                            return "QUAL_EXAM_MARKS_PERCENTAGE|For SC/ST/PH candidates minimum percentage should be 47.5%";
                        }
                    }

                    // ==========================
                    // OC & BC
                    // Minimum 50
                    // ==========================

                    else if (Admissionmodel.CATEGORY_NAME == "OC" ||
                             Admissionmodel.CATEGORY_NAME.StartsWith("BC"))
                    {
                        if (Admissionmodel.QUAL_EXAM_MARKS_PERCENTAGE < 50)
                        {
                            return "QUAL_EXAM_MARKS_PERCENTAGE|For OC & BC candidates minimum percentage should be 50%";
                        }
                    }

                    // ==========================
                    // PH Eligibility Declaration
                    // ==========================

                    if (Admissionmodel.PH == "YES")
                    {
                        if (Admissionmodel.CHECK_ELIGIBILITY_DISABILITY != "YES")
                        {
                            return "CHECK_ELIGIBILITY_DISABILITY|You are not eligible to apply for B.V.Sc & A.H";
                        }
                    }
                }



                // ==========================================
                // B.F.Sc
                // COURSE_ID = 2
                // ==========================================

                else if (Admissionmodel.COURSE_ID == 2)
                {
                    // ==========================
                    // ALL CATEGORIES
                    // Minimum 35
                    // ==========================

                    if (Admissionmodel.QUAL_EXAM_MARKS_PERCENTAGE < 35)
                    {
                        return "QUAL_EXAM_MARKS_PERCENTAGE|Minimum percentage should be 35%";
                    }
                }



                // ==========================================
                // BOTH
                // COURSE_ID = 3
                // ==========================================

                else if (Admissionmodel.COURSE_ID == 3)
                {
                    // ======================================
                    // B.V.Sc Rules Applicable
                    // ======================================

                    // SC / ST / PH
                    if (Admissionmodel.CATEGORY_NAME.StartsWith("SC") ||
                        Admissionmodel.CATEGORY_NAME.StartsWith("ST") ||
                        Admissionmodel.PH == "YES")
                    {
                        if (Admissionmodel.QUAL_EXAM_MARKS_PERCENTAGE < 47.5)
                        {
                            return "QUAL_EXAM_MARKS_PERCENTAGE|For B.V.Sc & A.H minimum percentage for SC/ST/PH should be 47.5%";
                        }
                    }

                    // OC & BC
                    else if (Admissionmodel.CATEGORY_NAME == "OC" ||
                             Admissionmodel.CATEGORY_NAME.StartsWith("BC"))
                    {
                        if (Admissionmodel.QUAL_EXAM_MARKS_PERCENTAGE < 50)
                        {
                            return "QUAL_EXAM_MARKS_PERCENTAGE|For B.V.Sc & A.H minimum percentage for OC & BC should be 50%";
                        }
                    }

                    // ======================================
                    // PH Eligibility Declaration
                    // ======================================

                    if (Admissionmodel.PH == "YES")
                    {
                        if (Admissionmodel.CHECK_ELIGIBILITY_DISABILITY != "YES")
                        {
                            return "CHECK_ELIGIBILITY_DISABILITY|You are not eligible to apply for B.V.Sc & A.H";
                        }
                    }
                }
                


                if (!ValidationHelper.IsValidPercentage(Admissionmodel.QUAL_EXAM_MARKS_PERCENTAGE.ToString()))
                {
                    return "QUAL_EXAM_MARKS_PERCENTAGE|Please Enter Valid Qual Exam Marks Percentage";

                }
  if (!ValidationHelper.IsPdfFile(
                            Admissionmodel.QUAL_EXAM_CERTIFICATE_FILE))
                    {

                        return "QUAL_EXAM_CERTIFICATE_FILE|Please upload Inter/Equivalent Certificate";


                    }
               

                


                if (!ValidationHelper.IsDropdownSelected(Admissionmodel.FARMER_QUOTA!))
                {
                    return "ddlFarmer|Please select caste Farmer Quota";
                }

                if (Admissionmodel.FARMER_QUOTA == "YES")
                {
                   
                        if (!ValidationHelper.IsPdfFile(Admissionmodel.FARMER_FORM_1_FILE))
                        {
                            return "FARMER_FORM_1_FILE|Please upload Annexure I (Non-Municipal Area Study Certificate)";
                        }
                    

                    if (Admissionmodel.FARMER_FORM_2_FILE == null && Admissionmodel.PAATTADAR_PASS_BOOK_1B_FILE == null)
                    {
                        return "FARMER_FORM_2_FILE|Either Annexure II (Agriculture Land Holding Certificate) (OR) Pattadar Passbook / 1B Adangal document needs to be uploaded.";
                    }

                    
                }
                

                
                if (!Admissionmodel.DECLARATION_ACCEPTED_SUBMIT)
                {
                    return "chkDeclarationSubmit|Please accept the declaration before submitting";
                }
                return "valid";
                #endregion
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion


        public async Task<string> InsertCandDetails(AdmissionModel Admissionmodel,int SUBMIT_STATUS,string IPADDRESS)
        {
            try
            {
                string folderPathConfig = Path.Combine(_configure["FilePaths:BasePath"]);
                var castecertificate = Admissionmodel.CASTE_CERTIFICATE_FILE;
                var EWScertificate = Admissionmodel.EWS_CERTIFICATE_FILE;

                var file1 = Admissionmodel.FARMER_FORM_1_FILE;
                var file2 = Admissionmodel.FARMER_FORM_2_FILE;
                var qualexamfile = Admissionmodel.QUAL_EXAM_CERTIFICATE_FILE;
                var pattadar = Admissionmodel.PAATTADAR_PASS_BOOK_1B_FILE;
                var sscmarksmemo = Admissionmodel.SSC_MARKS_MEMO_FILE;
                var sadaremfile = Admissionmodel.SADAREM_CERTIFICATE_FILE;

                var education_I_XII = Admissionmodel.EDUCATIONAL_CERTIFICATE_I_XII_FILE;
                var transfer_cert = Admissionmodel.TRANSFER_CERTIFICATE_FILE;
                var residence = Admissionmodel.RESIDENCE_CERTIFICATE_FILE;
                var eapcet_rankcard = Admissionmodel.EAPCET_RANKCARD_CERTIFICATE_FILE;

                var ncc_cert = Admissionmodel.NCC_CERTIFICATE_FILE;
                var cap_cert = Admissionmodel.CAP_CERTIFICATE_FILE;
                var sports_cert = Admissionmodel.SPORTS_CERTIFICATE_FILE;

                #region insert
                var model = await _repo.GetStudentAdmissionData(
                       Admissionmodel.EAPCET_HALL_TIC_NO,
                       Admissionmodel.DOB);




                string oldCategory =
   model.CATEGORY_NAME?.Trim().ToUpper() ?? "";

                model.CATEGORY_NAME = Admissionmodel.CATEGORY_NAME;
                model.ALTERNATE_MOBILE_NO = Admissionmodel.ALTERNATE_MOBILE_NO;
                model.CASTE_CATEGORY_TYPE = Admissionmodel.CASTE_CATEGORY_TYPE;
                model.EMAIL = Admissionmodel.EMAIL;
                model.CASTE_CERT_NO = Admissionmodel.CASTE_CERT_NO;
                model.MOBILE_NO = Admissionmodel.MOBILE_NO;
                model.AADHAR_NO = Admissionmodel.AADHAR_NO;
                model.ADDRESS = Admissionmodel.ADDRESS;


                model.PH_CERTIFICATE_NO = Admissionmodel.PH_CERTIFICATE_NO;
                model.PH = Admissionmodel.PH;
                model.COURSE_ID = Admissionmodel.COURSE_ID;
                
                model.QUAL_EXAM_MARKS_PERCENTAGE = Admissionmodel.QUAL_EXAM_MARKS_PERCENTAGE;
                model.PAATTADAR_PASS_BOOK_1B = Admissionmodel.PAATTADAR_PASS_BOOK_1B;
                
                model.CHECK_ELIGIBILITY_DISABILITY = Admissionmodel.CHECK_ELIGIBILITY_DISABILITY!;
                model.EWS_CATEGORY_TYPE = Admissionmodel.EWS_CATEGORY_TYPE;
                model.EWS = Admissionmodel.EWS;
                model.EWS_NUMBER = Admissionmodel.EWS_NUMBER;
                model.CASTE_CATEGORY_TYPE = Admissionmodel.CASTE_CATEGORY_TYPE;
                // =========================
                // MOVE DATA FROM AdmissionModel
                // TO InsertAdmissionModel
                // =========================

                InsertAdmissionModel insertModel = new InsertAdmissionModel();
                {
                    
                    insertModel.EAPCET_HALL_TIC_NO = model.EAPCET_HALL_TIC_NO;
                    insertModel.DOB = model.DOB;
                    insertModel.CAND_NAME = model.CAND_NAME;
                    insertModel.AADHAR_NO = model.AADHAR_NO;
                    insertModel.FATHER_NAME = model.FATHER_NAME;
                    insertModel.MOTHER_NAME = model.MOTHER_NAME;
                    insertModel.GENDER = model.GENDER.ToUpper() == "MALE" ? "M" : "F";
                    insertModel.ADDRESS = model.ADDRESS;
                    insertModel.EMAIL = model.EMAIL;
                    insertModel.MINORITY = model.MINORITY == "YES" ? 1 : 0;
                    insertModel.MINORITY_TYPE = MinorityHelper.GetMinorityTypeId(model.MINORITY_TYPE);
                    insertModel.EWS = model.EWS == "YES" ? 1 : 0;
                    insertModel.EWS_CATEGORY_TYPE = CasteCategoryTypeHelper.GetCasteCategoryTypeId(model.EWS_CATEGORY_TYPE);
                    insertModel.EWS_NUMBER = model.EWS_NUMBER;
                    insertModel.CASTE_CERT_NO = model.CASTE_CERT_NO;
                    insertModel.QUAL_EXAM_ID = model.QUAL_EXAM_ID;
                    insertModel.CATEGORY_ID = CategoryHelper.GetCategoryId(model.CATEGORY_NAME);


                    string newCategory = Admissionmodel.CATEGORY_NAME.Trim().ToUpper();
                    insertModel.CATEGORY_FLAG = oldCategory != newCategory ? 1 : 0;


                    insertModel.CAST_CATEGORY_TYPE = CasteCategoryTypeHelper.GetCasteCategoryTypeId(model.CASTE_CATEGORY_TYPE);
                    insertModel.MOBILE_NO = model.MOBILE_NO;
                    insertModel.ALTERNATE_MOBILE_NO = model.ALTERNATE_MOBILE_NO;
                    insertModel.PH =
                      !string.IsNullOrWhiteSpace(model.PH) &&
                            model.PH.ToUpper() == "YES"
                                 ? 1
                                 : 0;
                    insertModel.COURSE_ID = model.COURSE_ID;
                    
                    insertModel.PH_CERTIFICATE_NO = model.PH_CERTIFICATE_NO;
                    insertModel.NCC = model.NCC.ToUpper() == "YES" ? 1 : 0;
                    insertModel.CAP = model.CAP.ToUpper() == "YES" ? 1 : 0;
                    insertModel.SP_GAMES = model.SP_GAMES.ToUpper() == "YES" ? 1 : 0;
                    insertModel.QUAL_EXAM_MARKS_PERCENTAGE = model.QUAL_EXAM_MARKS_PERCENTAGE;
                    insertModel.RANK = model.RANK;
                    insertModel.EAPCET_MARKS = model.EAPCET_MARKS;
                    insertModel.QUAL_EXAM_HALL_TIC_NO = model.QUAL_EXAM_HALL_TIC_NO;
                    insertModel.QUAL_EXAM_ID = model.QUAL_EXAM_ID;

                    insertModel.CLASSI_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(model.CLASSI_STUDIED_DIST);
                    insertModel.CLASSII_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(model.CLASSII_STUDIED_DIST);
                    insertModel.CLASSIII_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(model.CLASSIII_STUDIED_DIST);
                    insertModel.CLASSIV_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(model.CLASSIV_STUDIED_DIST);
                    insertModel.CLASSV_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(model.CLASSV_STUDIED_DIST);
                    insertModel.CLASSVI_STUDIED_DIST =
                     DistrictHelper.GetDistrictId(model.CLASSVI_STUDIED_DIST);
                    insertModel.CLASSVII_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(model.CLASSVII_STUDIED_DIST);
                    insertModel.CLASSVIII_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(model.CLASSVIII_STUDIED_DIST);
                    insertModel.CLASSIX_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(model.CLASSIX_STUDIED_DIST);
                    insertModel.CLASSX_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(model.CLASSX_STUDIED_DIST);
                    insertModel.CLASSXI_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(model.CLASSXI_STUDIED_DIST);
                    insertModel.CLASSXII_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(model.CLASSXII_STUDIED_DIST);

                    insertModel.LOCAL_AREA_ID =
        LocalAreaHelper.GetLocalAreaId(model.LOCAL_AREA_NAME);

                    insertModel.CAND_LOCAL_AREA_ID =
                        LocalAreaHelper.GetLocalAreaId(model.CAND_LOCAL_AREA_NAME);

                    insertModel.CHECK_ELIGIBILITY_DISABILITY =
    string.IsNullOrWhiteSpace(Admissionmodel.CHECK_ELIGIBILITY_DISABILITY)
    ? null
    : Admissionmodel.CHECK_ELIGIBILITY_DISABILITY.ToUpper() == "YES"? 1: 0;

                    
                    

                    // ======================================
                    // FARMER QUOTA
                    // ======================================

                    insertModel.FARMER_QUOTA = !string.IsNullOrWhiteSpace(Admissionmodel.FARMER_QUOTA) &&
                        Admissionmodel.FARMER_QUOTA == "YES" ? 1 : 0;


                    #region File Upload
                    if (sadaremfile != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_SADAREM.pdf";

                        string folderPath = Path.Combine(folderPathConfig, model.EAPCET_HALL_TIC_NO);

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        string fullPath = Path.Combine(folderPath, fileName);

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await sadaremfile.CopyToAsync(stream);
                        }

                        insertModel.SADAREM_CERTIFICATE = fileName;
                    }
                    else
                    {
                        insertModel.SADAREM_CERTIFICATE = null;
                    }


                    if (sscmarksmemo != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_SSC_MEMO.pdf";

                        string folderPath = Path.Combine(folderPathConfig, model.EAPCET_HALL_TIC_NO);

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        string fullPath = Path.Combine(folderPath, fileName);

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await sscmarksmemo.CopyToAsync(stream);
                        }

                        insertModel.SSC_MARKS_MEMO = fileName;
                    }
                    else
                    {
                        insertModel.SSC_MARKS_MEMO = null;
                    }


                    if (castecertificate != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_CASTE_CERTIFICATE.pdf";

                        string folderPath = Path.Combine(folderPathConfig, model.EAPCET_HALL_TIC_NO);

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        string fullPath = Path.Combine(folderPath, fileName);

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await castecertificate.CopyToAsync(stream);
                        }

                        insertModel.CASTE_CERTIFICATE = fileName;
                    }
                    else
                    {
                        insertModel.CASTE_CERTIFICATE = null;
                    }

                    if (EWScertificate != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_EWS_CERTIFICATE.pdf";

                        string folderPath = Path.Combine(folderPathConfig, model.EAPCET_HALL_TIC_NO);

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        string fullPath = Path.Combine(folderPath, fileName);

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await EWScertificate.CopyToAsync(stream);
                        }

                        insertModel.EWS_CERTIFICATE = fileName;
                    }
                    else
                    {
                        insertModel.EWS_CERTIFICATE = null;
                    }

                    string farmerFolderPath = Path.Combine(folderPathConfig, model.EAPCET_HALL_TIC_NO);

                    if (!Directory.Exists(farmerFolderPath))
                    {
                        Directory.CreateDirectory(farmerFolderPath);
                    }


                    // ======================================
                    // FORM 1 PDF
                    // ======================================

                    if (Admissionmodel.FARMER_QUOTA == "YES")
                    {
                        if (file1 != null && file1.Length > 0)
                        {
                            string form1FileName =
                                model.EAPCET_HALL_TIC_NO + "_FORM1.pdf";

                            string form1Path =
                                Path.Combine(farmerFolderPath, form1FileName);

                            using (var stream = new FileStream(form1Path, FileMode.Create))
                            {
                                await file1.CopyToAsync(stream);
                            }


                            insertModel.FARMER_FORM_1 = form1FileName;
                        }
                        else
                        {
                            insertModel.FARMER_FORM_1 = null;
                        }


                        // ======================================
                        // FORM 2 PDF
                        // ======================================

                        if (file2 != null && file2.Length > 0)
                        {
                            string form2FileName =
                                model.EAPCET_HALL_TIC_NO + "_FORM2.pdf";

                            string form2Path =
                                Path.Combine(farmerFolderPath, form2FileName);

                            using (var stream = new FileStream(form2Path, FileMode.Create))
                            {
                                await file2.CopyToAsync(stream);
                            }

                            insertModel.FARMER_FORM_2 = form2FileName;
                        }
                        else
                        {
                            insertModel.FARMER_FORM_2 = null;
                        }


                        // ======================================
                        // PATTADAR PDF
                        // ======================================

                        if (pattadar != null && pattadar.Length > 0)
                        {
                            string pattadarFileName =
                                model.EAPCET_HALL_TIC_NO + "_PATTADAR.pdf";

                            string pattadarPath =
                                Path.Combine(farmerFolderPath, pattadarFileName);

                            using (var stream = new FileStream(pattadarPath, FileMode.Create))
                            {
                                await pattadar.CopyToAsync(stream);
                            }

                            insertModel.PAATTADAR_PASS_BOOK_1B = pattadarFileName;
                        }
                        else
                        {
                            insertModel.PAATTADAR_PASS_BOOK_1B = null;
                        }
                    }
                    else
                    {
                        insertModel.FARMER_FORM_1 = null;
                        insertModel.FARMER_FORM_2 = null;
                        insertModel.PAATTADAR_PASS_BOOK_1B = null;
                    }


                    if (qualexamfile != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_QUAL_CERTIFICATE.pdf";

                        string folderPath = Path.Combine(folderPathConfig, model.EAPCET_HALL_TIC_NO);

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        string fullPath = Path.Combine(folderPath, fileName);

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await qualexamfile.CopyToAsync(stream);
                        }

                        insertModel.QUAL_EXAM_CERTIFICATE = fileName;
                    }
                    else
                    {
                        insertModel.QUAL_EXAM_CERTIFICATE = null;
                    }


                    #region Added by Rithvik on 28/05/2026
                    if (education_I_XII != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_EDUCATIONAL_CLASS_1_TO_12.pdf";

                        string folderPath = Path.Combine(folderPathConfig, model.EAPCET_HALL_TIC_NO);

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        string fullPath = Path.Combine(folderPath, fileName);

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await education_I_XII.CopyToAsync(stream);
                        }

                        insertModel.EDUCATIONAL_CERTIFICATE_I_XII = fileName;
                    }
                    else
                    {
                        insertModel.EDUCATIONAL_CERTIFICATE_I_XII = null;
                    }


                    if (transfer_cert != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_TRANSFER_CERTIFICATE.pdf";

                        string folderPath = Path.Combine(folderPathConfig, model.EAPCET_HALL_TIC_NO);

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        string fullPath = Path.Combine(folderPath, fileName);

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await transfer_cert.CopyToAsync(stream);
                        }

                        insertModel.TRANSFER_CERTIFICATE = fileName;
                    }
                    else
                    {
                        insertModel.TRANSFER_CERTIFICATE = null;
                    }


                    if (eapcet_rankcard != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_EAPCET_RANKCARD.pdf";

                        string folderPath = Path.Combine(folderPathConfig, model.EAPCET_HALL_TIC_NO);

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        string fullPath = Path.Combine(folderPath, fileName);

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await eapcet_rankcard.CopyToAsync(stream);
                        }

                        insertModel.EAPCET_RANKCARD_CERTIFICATE = fileName;
                    }
                    else
                    {
                        insertModel.EAPCET_RANKCARD_CERTIFICATE = null;
                    }


                    if (residence != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_RESIDENCE.pdf";

                        string folderPath = Path.Combine(folderPathConfig, model.EAPCET_HALL_TIC_NO);

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        string fullPath = Path.Combine(folderPath, fileName);

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await residence.CopyToAsync(stream);
                        }

                        insertModel.RESIDENCE_CERTIFICATE = fileName;
                    }
                    else
                    {
                        insertModel.RESIDENCE_CERTIFICATE = null;
                    }


                    if (Admissionmodel.NCC == "YES")
                    {
                        if (ncc_cert != null)
                        {
                            string fileName =
                                model.EAPCET_HALL_TIC_NO + "_NCC_CERTIFICATE.pdf";

                            string folderPath = Path.Combine(folderPathConfig, model.EAPCET_HALL_TIC_NO);

                            if (!Directory.Exists(folderPath))
                            {
                                Directory.CreateDirectory(folderPath);
                            }

                            string fullPath = Path.Combine(folderPath, fileName);

                            using (var stream = new FileStream(fullPath, FileMode.Create))
                            {
                                await ncc_cert.CopyToAsync(stream);
                            }

                            insertModel.NCC_CERTIFICATE = fileName;
                        }
                        else
                        {
                            insertModel.NCC_CERTIFICATE = null;
                        }
                    }
                    else
                    {
                        insertModel.NCC_CERTIFICATE = null;
                    }


                    // ======================================
                    // CAP CERTIFICATE UPLOAD
                    // ======================================

                    if (Admissionmodel.CAP == "YES")
                    {
                        if (cap_cert != null)
                        {
                            string fileName =
                                model.EAPCET_HALL_TIC_NO + "_CAP_CERTIFICATE.pdf";

                            string folderPath = Path.Combine(folderPathConfig, model.EAPCET_HALL_TIC_NO);

                            if (!Directory.Exists(folderPath))
                            {
                                Directory.CreateDirectory(folderPath);
                            }

                            string fullPath = Path.Combine(folderPath, fileName);

                            using (var stream = new FileStream(fullPath, FileMode.Create))
                            {
                                await cap_cert.CopyToAsync(stream);
                            }

                            insertModel.CAP_CERTIFICATE = fileName;
                        }
                        else
                        {
                            insertModel.CAP_CERTIFICATE = null;
                        }
                    }
                    else
                    {
                        insertModel.CAP_CERTIFICATE = null;
                    }


                    // ======================================
                    // SPORTS CERTIFICATE UPLOAD
                    // ======================================

                    if (Admissionmodel.SP_GAMES == "YES")
                    {
                        if (sports_cert != null)
                        {
                            string fileName =
                                model.EAPCET_HALL_TIC_NO + "_SPORTS_CERTIFICATE.pdf";

                            string folderPath = Path.Combine(folderPathConfig, model.EAPCET_HALL_TIC_NO);

                            if (!Directory.Exists(folderPath))
                            {
                                Directory.CreateDirectory(folderPath);
                            }

                            string fullPath = Path.Combine(folderPath, fileName);

                            using (var stream = new FileStream(fullPath, FileMode.Create))
                            {
                                await sports_cert.CopyToAsync(stream);
                            }

                            insertModel.SPORTS_CERTIFICATE = fileName;
                        }
                        else
                        {
                            insertModel.SPORTS_CERTIFICATE = null;
                        }
                    }
                    else
                    {
                        insertModel.SPORTS_CERTIFICATE = null;
                    }


                    #endregion


                    #endregion
                    insertModel.SUBMIT_STATUS = SUBMIT_STATUS;
                    insertModel.SUBMITTED_IP = IPADDRESS;



                }
                ;
                #endregion

                string result =
                    await _repo.InsertAdmissionData(insertModel);

                //if (result == "INSERTED")
                //{
                //    //string Email, string Name, string ReferenceID, string strAmount, string FromCETName, string SubjectCET, string TeamName)
                //    await _emailService.SendMail(insertModel.EMAIL, insertModel.CAND_NAME, "APPLICATION", "", "", "", "PVNR_VETERINARY");
                //    await _smsService.SendSMS(insertModel.MOBILE_NO, "PVNR_VETERINARY", insertModel.CAND_NAME, "APPLICATION", "", "");
                //}


                return result;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        #region Confirm Cand Details
        public async Task<string> ConfirmCandDetails(string EapcetHallticketNo, string Dob, string ipadress)
        {
            try
            {
                string result = await _repo.ConfirmAdmissionData(EapcetHallticketNo, Dob, ipadress);
                return result;

            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        #endregion


        private async Task SaveFileWithTiming(IFormFile file, string filePath)
        {
            if (file == null)
                return;

            var sw = System.Diagnostics.Stopwatch.StartNew();

            Console.WriteLine($"Started: {file.FileName}");

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            sw.Stop();

            Console.WriteLine(
                $"Completed: {file.FileName}, Size: {file.Length / 1024.0:F2} KB, Time: {sw.ElapsedMilliseconds} ms");
        }
    }
}