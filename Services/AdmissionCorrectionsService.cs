using PVNR_VETERINARY.Helpers;
using PVNR_VETERINARY.Models;
using PVNR_VETERINARY.Models.AdmissionCorrectionsModel;
using PVNR_VETERINARY.Repos;
using System.Drawing;

namespace PVNR_VETERINARY.Services
{
    public class AdmissionCorrectionsService : IAdmissionCorrectionsService
    {
        private readonly IAdmissionCorrectionsRepo _acRepo;
        private readonly IConfiguration _configure;

        public AdmissionCorrectionsService(IAdmissionCorrectionsRepo acRepo, IConfiguration configure)
        {
            _acRepo = acRepo;
            _configure = configure;
        }
        public async Task InsertOTP(string HallTicket, string OTP)
        {
            await _acRepo.InsertCandOTP(HallTicket, OTP);
        }
        public async Task<string> GetLatestOTP(string HallTicket)
        {
            return await _acRepo.GetLatestCandOTP(HallTicket);
        }

        public async Task<AdmissionModel> GetCorrectionsData(string hallTicketNo, string dob)
        {
            return await _acRepo.GetCorrectionsCandData(hallTicketNo, dob);
        }

        public async Task<AdmissionModel> GetCORRECTIONS(string hallTicket, string dob)
        {
            return await _acRepo.GetCorrections(hallTicket, dob);
        }

        public async Task<bool> SendSMS(string message, string mobile)
        {
            try
            {
                var smsClient = new TSCHE_SMS.PaymentReverificationSoapClient(
    TSCHE_SMS.PaymentReverificationSoapClient.EndpointConfiguration.PaymentReverificationSoap);

                var response = await smsClient.TSCHE_SMSAsync(message, mobile, "PVNRH");

                bool status = response.Body.TSCHE_SMSResult;

                return status;
            }
            catch
            {
                return false;
            }
        }

        #region Validations
        public async Task<string> CorrectionValidations(AdmissionCorrectionModel Admissioncorrectionmodel)
        {
            try
            {
                #region Validations
                var castecertificate = Admissioncorrectionmodel.CASTE_CERTIFICATE_FILE;
                var EWScertificate = Admissioncorrectionmodel.EWS_CERTIFICATE_FILE;

                var file1 = Admissioncorrectionmodel.FARMER_FORM_1_FILE;
                var file2 = Admissioncorrectionmodel.FARMER_FORM_2_FILE;
                var qualexamfile = Admissioncorrectionmodel.QUAL_EXAM_CERTIFICATE_FILE;
                var pattadar = Admissioncorrectionmodel.PAATTADAR_PASS_BOOK_1B_FILE;
                var sscmarksmemo = Admissioncorrectionmodel.SSC_MARKS_MEMO_FILE;
                var sadaremfile = Admissioncorrectionmodel.SADAREM_CERTIFICATE_FILE;

                var education_I_XII = Admissioncorrectionmodel.EDUCATIONAL_CERTIFICATE_I_XII_FILE;
                var transfer_cert = Admissioncorrectionmodel.TRANSFER_CERTIFICATE_FILE;
                var residence = Admissioncorrectionmodel.RESIDENCE_CERTIFICATE_FILE;
                var eapcet_rankcard = Admissioncorrectionmodel.EAPCET_RANKCARD_CERTIFICATE_FILE;

                var ncc_cert = Admissioncorrectionmodel.NCC_CERTIFICATE_FILE;
                var cap_cert = Admissioncorrectionmodel.CAP_CERTIFICATE_FILE;
                var sports_cert = Admissioncorrectionmodel.SPORTS_CERTIFICATE_FILE;

                var dbData = await _acRepo.GetCorrections(Admissioncorrectionmodel.EAPCET_HALL_TIC_NO, Admissioncorrectionmodel.DOB);

                if (dbData == null)
                {
                    return "Candidate details not found.";
                }


                // Compare values
                bool isNameChanged =
                    !string.Equals(dbData.CAND_NAME?.Trim(), Admissioncorrectionmodel.CAND_NAME?.Trim(), StringComparison.OrdinalIgnoreCase);

                bool isFatherChanged = !string.Equals(dbData.FATHER_NAME?.Trim(), Admissioncorrectionmodel.FATHER_NAME?.Trim(), StringComparison.OrdinalIgnoreCase);

                bool isMotherChanged = !string.Equals(dbData.MOTHER_NAME?.Trim(), Admissioncorrectionmodel.MOTHER_NAME?.Trim(), StringComparison.OrdinalIgnoreCase);

                bool  isGenderChanged = !string.Equals(dbData.GENDER?.Trim(), Admissioncorrectionmodel.GENDER?.Trim(),
    StringComparison.OrdinalIgnoreCase);

                bool isPersonalDetailsChanged = isNameChanged || isFatherChanged || isMotherChanged || isGenderChanged;

                // SSC Memo mandatory if any personal detail changed
                if (isPersonalDetailsChanged)
                {
                    if (sscmarksmemo == null)
                    {
                        if (!ValidationHelper.IsPdfFile(sscmarksmemo))
                        {
                            return "sscmarksmemo|Please upload SSC Marks Memo";
                        }
                    }
                }
                bool isNCCChanged = dbData.NCC != Admissioncorrectionmodel.NCC;
                bool isCAPChanged = dbData.CAP != Admissioncorrectionmodel.CAP;
                bool isSportsChanged = dbData.SP_GAMES != Admissioncorrectionmodel.SP_GAMES;

                bool isEWS=dbData.EWS!= Admissioncorrectionmodel.EWS;
                bool isEWSCategoryType = dbData.EWS_CATEGORY_TYPE != Admissioncorrectionmodel.EWS_CATEGORY_TYPE;
                bool isEWSNumber = dbData.EWS_NUMBER != Admissioncorrectionmodel.EWS_NUMBER;

                if (Admissioncorrectionmodel.CATEGORY_NAME == "OC" && Admissioncorrectionmodel.EWS.ToUpper() == "YES")
                {
                    if (!ValidationHelper.IsDropdownSelected(Admissioncorrectionmodel.EWS_CATEGORY_TYPE))
                    {

                        return "ddlEWSCategoryType|Please select EWS category from";

                    }
                    if (!ValidationHelper.IsAlphaNumeric(Admissioncorrectionmodel.EWS_NUMBER))
                    {

                        return "txtEwsNumber|Please Enter EWS Certificate Number";
                    }
                    if (isEWS || isEWSCategoryType || isEWSNumber)
                    {
                        if (EWScertificate == null)
                        {
                            if (!ValidationHelper.IsPdfFile(EWScertificate))
                            {
                                return "ewscertificate|Please upload EWS Certificate";
                            }
                        }
                    }
                    
                }
                #region NCC,CAP,SPORTS
                if (Admissioncorrectionmodel.NCC == null)
                {
                    if (dbData.NCC == "YES")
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
                }

                if (Admissioncorrectionmodel.CAP == null)
                {
                    if (dbData.CAP == "YES")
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
                }

                if (Admissioncorrectionmodel.SP_GAMES == null)
                {
                    if (dbData.SP_GAMES == "YES")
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
                }


                if (isNCCChanged && Admissioncorrectionmodel.NCC == "YES")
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

                if (isCAPChanged && Admissioncorrectionmodel.CAP == "YES")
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

                if (isSportsChanged && Admissioncorrectionmodel.SP_GAMES == "YES")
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

                #endregion

                if (!ValidationHelper.IsDropdownSelected(
                           Admissioncorrectionmodel.CAND_LOCAL_AREA_NAME))
                {
                    return "ddlcandlocalarea|Please select Area Of Reservation";
                }

                bool islacalareaname = dbData.CAND_LOCAL_AREA_NAME != Admissioncorrectionmodel.CAND_LOCAL_AREA_NAME;
                if (islacalareaname && Admissioncorrectionmodel.CAND_LOCAL_AREA_NAME.ToUpper() == "UNRESERVED")
                {
                    if (residence == null)
                    {
                        if (!ValidationHelper.IsPdfFile(
                                Admissioncorrectionmodel.RESIDENCE_CERTIFICATE_FILE))
                        {

                            return "RESIDENCE_CERTIFICATE_FILE|Please upload Residence Certificate";


                        }
                    }
                }


                if (!ValidationHelper.IsValidPercentage(Convert.ToDouble(Admissioncorrectionmodel.QUAL_EXAM_MARKS_PERCENTAGE)))
                {
                    return "QUAL_EXAM_MARKS_PERCENTAGE|Please Enter Qual Exam Percentage between 1 to 100";

                }
                // ==========================================
                // B.V.Sc & A.H
                // COURSE_ID = 1
                // ==========================================

                if (dbData.COURSE_ID == 1)
                {
                    // ==========================
                    // SC / ST / PH
                    // Minimum 47.5
                    // ==========================

                    if (dbData.CATEGORY_NAME.StartsWith("SC") ||
                        dbData.CATEGORY_NAME.StartsWith("ST") ||
                        dbData.PH == "1")
                    {
                        if (Admissioncorrectionmodel.QUAL_EXAM_MARKS_PERCENTAGE < 47.5)
                        {
                            return "QUAL_EXAM_MARKS_PERCENTAGE|For SC/ST/PH candidates minimum percentage should be 47.5%";
                        }
                    }

                    // ==========================
                    // OC & BC
                    // Minimum 50
                    // ==========================

                    else if (dbData.CATEGORY_NAME == "OC" ||
                             dbData.CATEGORY_NAME.StartsWith("BC"))
                    {
                        if (Admissioncorrectionmodel.QUAL_EXAM_MARKS_PERCENTAGE < 50)
                        {
                            return "QUAL_EXAM_MARKS_PERCENTAGE|For OC & BC candidates minimum percentage should be 50%";
                        }
                    }

                    // ==========================
                    // PH Eligibility Declaration
                    // ==========================

                    if (dbData.PH == "1")
                    {
                        if (dbData.CHECK_ELIGIBILITY_DISABILITY != "1")
                        {
                            return "CHECK_ELIGIBILITY_DISABILITY|You are not eligible to apply for B.V.Sc & A.H";
                        }
                    }
                }



                // ==========================================
                // B.F.Sc
                // COURSE_ID = 2
                // ==========================================

                else if (dbData.COURSE_ID == 2)
                {
                    // ==========================
                    // ALL CATEGORIES
                    // Minimum 35
                    // ==========================

                    if (Admissioncorrectionmodel.QUAL_EXAM_MARKS_PERCENTAGE < 35)
                    {
                        return "QUAL_EXAM_MARKS_PERCENTAGE|Minimum percentage should be 35%";
                    }
                }



                // ==========================================
                // BOTH
                // COURSE_ID = 3
                // ==========================================

                else if (dbData.COURSE_ID == 3)
                {
                    // ======================================
                    // B.V.Sc Rules Applicable
                    // ======================================

                    // SC / ST / PH
                    if (dbData.CATEGORY_NAME.StartsWith("SC") ||
                        dbData.CATEGORY_NAME.StartsWith("ST") ||
                        dbData.PH == "1")
                    {
                        if (Admissioncorrectionmodel.QUAL_EXAM_MARKS_PERCENTAGE < 47.5)
                        {
                            return "QUAL_EXAM_MARKS_PERCENTAGE|For B.V.Sc & A.H minimum percentage for SC/ST/PH should be 47.5%";
                        }
                    }

                    // OC & BC
                    else if (dbData.CATEGORY_NAME == "OC" ||
                             dbData.CATEGORY_NAME.StartsWith("BC"))
                    {
                        if (Admissioncorrectionmodel.QUAL_EXAM_MARKS_PERCENTAGE < 50)
                        {
                            return "QUAL_EXAM_MARKS_PERCENTAGE|For B.V.Sc & A.H minimum percentage for OC & BC should be 50%";
                        }
                    }

                    // ======================================
                    // PH Eligibility Declaration
                    // ======================================

                    if (dbData.PH == "1")
                    {
                        if (dbData.CHECK_ELIGIBILITY_DISABILITY != "1")
                        {
                            return "CHECK_ELIGIBILITY_DISABILITY|You are not eligible to apply for B.V.Sc & A.H";
                        }
                    }
                }



                if (!ValidationHelper.IsValidPercentage(Admissioncorrectionmodel.QUAL_EXAM_MARKS_PERCENTAGE.ToString()))
                {
                    return "QUAL_EXAM_MARKS_PERCENTAGE|Please Enter Valid Qual Exam Marks Percentage";

                }

                bool isAgrregateChanged =
                    !string.Equals(dbData.QUAL_EXAM_MARKS_PERCENTAGE.ToString().Trim(), Admissioncorrectionmodel.QUAL_EXAM_MARKS_PERCENTAGE.ToString()?.Trim(), StringComparison.OrdinalIgnoreCase);

                if (isAgrregateChanged)
                {
                    return "QUAL_EXAM_CERTIFICATE_FILE|Please Inter/Equvalent Certificate";
                }

                bool isFormaerquota = dbData.FARMER_QUOTA != Admissioncorrectionmodel.FARMER_QUOTA;
                if (isFormaerquota && Admissioncorrectionmodel.FARMER_QUOTA == "YES")
                {
                    if (Admissioncorrectionmodel.FARMER_FORM_1_FILE == null)
                    {
                        if (!ValidationHelper.IsPdfFile(Admissioncorrectionmodel.FARMER_FORM_1_FILE))
                        {
                            return "FARMER_FORM_1_FILE|Please upload Annexure I (Non-Municipal Area Study Certificate)";
                        }
                    }

                    if (Admissioncorrectionmodel.FARMER_FORM_2_FILE == null && Admissioncorrectionmodel.PAATTADAR_PASS_BOOK_1B_FILE == null)
                    {
                        return "FARMER_FORM_2_FILE|Either Annexure II (Agriculture Land Holding Certificate) (OR) Pattadar Passbook / 1B Adangal document needs to be uploaded.";
                    }


                }
                if (!Admissioncorrectionmodel.DECLARATION_ACCEPTED_SUBMIT)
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


        public async Task<string> InsertCandCorrectionsDetails(AdmissionCorrectionModel Admissionmodel, int SUBMIT_STATUS, string IPADDRESS)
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
                var model = await _acRepo.GetCorrections(
                       Admissionmodel.EAPCET_HALL_TIC_NO,
                       Admissionmodel.DOB);



                InsertCorrectionsModel insertModel = new InsertCorrectionsModel();
                {

                    insertModel.EAPCET_HALL_TIC_NO = model.EAPCET_HALL_TIC_NO;
                    insertModel.DOB = model.DOB;
                    insertModel.PAYMENT_ID = model.PAYMENT_ID;
                    insertModel.CAND_NAME = model.CAND_NAME;
                    insertModel.AADHAR_NO = model.AADHAR_NO;
                    insertModel.FATHER_NAME = Admissionmodel.FATHER_NAME;
                    insertModel.MOTHER_NAME = Admissionmodel.MOTHER_NAME;
                    insertModel.GENDER = Admissionmodel.GENDER;

                    insertModel.EWS = string.IsNullOrWhiteSpace(Admissionmodel.EWS) ? 0
    : Admissionmodel.EWS.Equals("YES", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                    //insertModel.EWS = (Admissionmodel.EWS ?? "").ToUpper() == "YES" ? 1 : 0;
                    //insertModel.EWS = 0;
                    insertModel.EWS_CATEGORY_TYPE = CasteCategoryTypeHelper.GetCasteCategoryTypeId(Admissionmodel.EWS_CATEGORY_TYPE);
                    insertModel.EWS_NUMBER = Admissionmodel.EWS_NUMBER;


                    if (EWScertificate != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_EWS_CERTIFICATE_CORRECTIONS.pdf";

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
                        insertModel.EWS_CERTIFICATE = model.EWS_CERTIFICATE;
                    }

                    if (sscmarksmemo != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_SSC_MEMO_CORRECTIONS.pdf";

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
                        insertModel.SSC_MARKS_MEMO = model.SSC_MARKS_MEMO;
                    }
                    #region NCC CAP SP_GAMES

                    if (Admissionmodel.NCC == null)
                    {
                        insertModel.NCC = model.NCC.ToUpper() == "YES" ? 1 : 0;
                    }
                    else
                    {
                        insertModel.NCC = Admissionmodel.NCC.ToUpper() == "YES" ? 1 : 0;
                    }

                    if (Admissionmodel.CAP == null)
                    {
                        insertModel.CAP = model.CAP.ToUpper() == "YES" ? 1 : 0;
                    }
                    else
                    {
                        insertModel.CAP = Admissionmodel.CAP.ToUpper() == "YES" ? 1 : 0;
                    }

                    if (Admissionmodel.SP_GAMES == null)
                    {
                        insertModel.SP_GAMES = model.SP_GAMES.ToUpper() == "YES" ? 1 : 0;
                    }
                    else
                    {
                        insertModel.SP_GAMES = Admissionmodel.SP_GAMES.ToUpper() == "YES" ? 1 : 0;
                    }

                    #endregion

                    if (Admissionmodel.NCC == null)
                    {
                        if (model.NCC == "YES")
                        {
                            if (ncc_cert != null)
                            {
                                string fileName =
                                    model.EAPCET_HALL_TIC_NO + "_NCC_CERTIFICATE_CORRECTIONS.pdf";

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
                                insertModel.NCC_CERTIFICATE = model.NCC_CERTIFICATE;
                            }
                        }
                        else
                        {
                            insertModel.NCC_CERTIFICATE = null;
                        }
                    }

                    else
                    {
                        if (Admissionmodel.NCC == "YES")
                        {
                            if (ncc_cert != null)
                            {
                                string fileName =
                                    model.EAPCET_HALL_TIC_NO + "_NCC_CERTIFICATE_CORRECTIONS.pdf";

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
                                insertModel.NCC_CERTIFICATE = model.NCC_CERTIFICATE;
                            }
                        }
                        else
                        {
                            insertModel.NCC_CERTIFICATE = null;
                        }

                    }



                    // ======================================
                    // CAP CERTIFICATE UPLOAD
                    // ======================================

                    if (Admissionmodel.CAP == null)
                    {
                        if (model.CAP == "YES")
                        {
                            if (cap_cert != null)
                            {
                                string fileName =
                                    model.EAPCET_HALL_TIC_NO + "_CAP_CERTIFICATE_CORRECTIONS.pdf";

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
                                insertModel.CAP_CERTIFICATE = model.CAP_CERTIFICATE;
                            }
                        }
                        else
                        {
                            insertModel.CAP_CERTIFICATE = null;
                        }
                    }
                    else
                    {
                        if (Admissionmodel.CAP == "YES")
                        {
                            if (cap_cert != null)
                            {
                                string fileName =
                                    model.EAPCET_HALL_TIC_NO + "_CAP_CERTIFICATE_CORRECTIONS.pdf";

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
                                insertModel.CAP_CERTIFICATE = model.CAP_CERTIFICATE;
                            }
                        }
                        else
                        {
                            insertModel.CAP_CERTIFICATE = null;
                        }

                    }


                    // ======================================
                    // SPORTS CERTIFICATE UPLOAD
                    // ======================================

                    if (Admissionmodel.SP_GAMES == null)
                    {
                        if (model.SP_GAMES == "YES")
                        {
                            if (sports_cert != null)
                            {
                                string fileName =
                                    model.EAPCET_HALL_TIC_NO + "_SPORTS_CERTIFICATE_CORRECTIONS.pdf";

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
                                insertModel.SPORTS_CERTIFICATE = model.SPORTS_CERTIFICATE;
                            }
                        }
                        else
                        {
                            insertModel.SPORTS_CERTIFICATE = null;
                        }
                    }

                    else
                    {
                        if (Admissionmodel.SP_GAMES == "YES")
                        {
                            if (sports_cert != null)
                            {
                                string fileName =
                                    model.EAPCET_HALL_TIC_NO + "_SPORTS_CERTIFICATE_CORRECTIONS.pdf";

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
                                insertModel.SPORTS_CERTIFICATE = model.SPORTS_CERTIFICATE;
                            }
                        }
                        else
                        {
                            insertModel.SPORTS_CERTIFICATE = null;
                        }
                    }


                    //insertModel.CASTE_CERT_NO = model.CASTE_CERT_NO;
                    //insertModel.QUAL_EXAM_ID = model.QUAL_EXAM_ID;


                    insertModel.CLASSI_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(Admissionmodel.CLASSI_STUDIED_DIST);
                    insertModel.CLASSII_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(Admissionmodel.CLASSII_STUDIED_DIST);
                    insertModel.CLASSIII_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(Admissionmodel.CLASSIII_STUDIED_DIST);
                    insertModel.CLASSIV_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(Admissionmodel.CLASSIV_STUDIED_DIST);
                    insertModel.CLASSV_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(Admissionmodel.CLASSV_STUDIED_DIST);
                    insertModel.CLASSVI_STUDIED_DIST =
                     DistrictHelper.GetDistrictId(Admissionmodel.CLASSVI_STUDIED_DIST);
                    insertModel.CLASSVII_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(Admissionmodel.CLASSVII_STUDIED_DIST);
                    insertModel.CLASSVIII_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(Admissionmodel.CLASSVIII_STUDIED_DIST);
                    insertModel.CLASSIX_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(Admissionmodel.CLASSIX_STUDIED_DIST);
                    insertModel.CLASSX_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(Admissionmodel.CLASSX_STUDIED_DIST);
                    insertModel.CLASSXI_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(Admissionmodel.CLASSXI_STUDIED_DIST);
                    insertModel.CLASSXII_STUDIED_DIST =
                        DistrictHelper.GetDistrictId(Admissionmodel.CLASSXII_STUDIED_DIST);

                    if (education_I_XII != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_EDUCATIONAL_CLASS_1_TO_12_CORRECTIONS.pdf";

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
                        insertModel.EDUCATIONAL_CERTIFICATE_I_XII = model.EDUCATIONAL_CERTIFICATE_I_XII;
                    }

                    insertModel.CAND_LOCAL_AREA_ID =
                        LocalAreaHelper.GetLocalAreaId(Admissionmodel.CAND_LOCAL_AREA_NAME);

                    insertModel.QUAL_EXAM_HALL_TIC_NO = model.QUAL_EXAM_HALL_TIC_NO;
                    insertModel.QUAL_EXAM_ID = model.QUAL_EXAM_ID;
                    insertModel.QUAL_EXAM_MARKS_PERCENTAGE = Admissionmodel.QUAL_EXAM_MARKS_PERCENTAGE==0?
                        model.QUAL_EXAM_MARKS_PERCENTAGE :Admissionmodel.QUAL_EXAM_MARKS_PERCENTAGE;




                    if (qualexamfile != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_QUAL_CERTIFICATE_CORRECTIONS.pdf";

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
                        insertModel.QUAL_EXAM_CERTIFICATE = model.QUAL_EXAM_CERTIFICATE;
                    }

                    insertModel.FARMER_QUOTA = !string.IsNullOrWhiteSpace(Admissionmodel.FARMER_QUOTA)
    ? (byte)(Admissionmodel.FARMER_QUOTA.Equals("Yes", StringComparison.OrdinalIgnoreCase) ? 1 : 0)
    : (byte)0;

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
                                model.EAPCET_HALL_TIC_NO + "_FORM1_CORRECTIONS.pdf";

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
                            insertModel.FARMER_FORM_1 = model.FARMER_FORM_1;
                        }


                        // ======================================
                        // FORM 2 PDF
                        // ======================================

                        if (file2 != null && file2.Length > 0)
                        {
                            string form2FileName =
                                model.EAPCET_HALL_TIC_NO + "_FORM2_CORRECTIONS.pdf";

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
                            insertModel.FARMER_FORM_2 = model.FARMER_FORM_2;
                        }


                        // ======================================
                        // PATTADAR PDF
                        // ======================================

                        if (pattadar != null && pattadar.Length > 0)
                        {
                            string pattadarFileName =
                                model.EAPCET_HALL_TIC_NO + "_PATTADAR_CORRECTIONS.pdf";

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
                            insertModel.PAATTADAR_PASS_BOOK_1B = model.PAATTADAR_PASS_BOOK_1B;
                        }
                    }
                    else
                    {
                        insertModel.FARMER_FORM_1 = null;
                        insertModel.FARMER_FORM_2 = null;
                        insertModel.PAATTADAR_PASS_BOOK_1B = null;
                    }

                    insertModel.CHECK_ELIGIBILITY_DISABILITY =
    string.IsNullOrWhiteSpace(Admissionmodel.CHECK_ELIGIBILITY_DISABILITY) ? null : Admissionmodel.CHECK_ELIGIBILITY_DISABILITY.ToUpper() == "YES" ? 1 : 0;

                    insertModel.CREATED_IP = IPADDRESS;


                    #region Added

                    if (castecertificate != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_CASTE_CERTIFICATE_CORRECTIONS.pdf";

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
                        insertModel.CASTE_CERTIFICATE = model.CASTE_CERTIFICATE;
                    }


                    if (sadaremfile != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_SADAREM_CORRECTIONS.pdf";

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
                        insertModel.SADAREM_CERTIFICATE = model.SADAREM_CERTIFICATE;
                    }

                    if (transfer_cert != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_TRANSFER_CERTIFICATE_CORRECTIONS.pdf";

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


                    if (residence != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_RESIDENCE_CORRECTIONS.pdf";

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
                        insertModel.RESIDENCE_CERTIFICATE = model.RESIDENCE_CERTIFICATE;
                    }


                    if (eapcet_rankcard != null)
                    {
                        string fileName =
                            model.EAPCET_HALL_TIC_NO + "_EAPCET_RANKCARD_CORRECTIONS.pdf";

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
                        insertModel.EAPCET_RANKCARD_CERTIFICATE = model.EAPCET_RANKCARD_CERTIFICATE;
                    }

                    #endregion
                }
                ;
                #endregion


                string result = await _acRepo.UpdateCandidateCorrections(insertModel);

                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
