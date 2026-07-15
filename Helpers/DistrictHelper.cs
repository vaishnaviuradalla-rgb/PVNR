using Microsoft.AspNetCore.Mvc.Rendering;

namespace PVNR_VETERINARY.Helpers
{
    public static class DistrictHelper
    {
        private static readonly Dictionary<string, string> DistrictMap =
            new Dictionary<string, string>()
        {
                { "ADILABAD","1" },
                 { "BHADRADRI KOTHAGUDEM","2"               },
                 { "HYDERABAD","3"                          },
                 { "JAGTIAL", "4"                           },
                 { "JANGAON", "5"                           },
                 { "JAYASHANKAR BHUPALAPALLY","6"           },
                 { "JOGULAMBA GADWAL", "7"                  },
                 { "KAMAREDDY", "8"                         },
                 { "KARIMNAGAR", "9"                        },
                 { "KHAMMAM", "10"                          },
                 { "KUMARAMBHEEM ASIFABAD","11"             },
                 { "MAHABUBABAD",          "12"             },
                 { "MAHABUBNAGAR",         "13"             },
                 { "MANCHERIAL",           "14"             },
                 { "MEDAK",                "15"             },
                 { "MEDCHAL–MALKAJGIRI",   "16"             },
                 { "NAGARKURNOOL",         "17"             },
                 { "NALGONDA",             "18"             },
                 { "NIRMAL",               "19"             },
                 { "NIZAMABAD",            "20"             },  
                 { "PEDDAPALLI",           "21"             },
                 { "RAJANNA SIRCILLA",     "22"             },
                 { "RANGA REDDY",          "23"             },
                 { "SANGAREDDY",           "24"             },
                 { "SIDDIPET",             "25"             },
                 { "SURYAPET",             "26"             },
                 { "VIKARABAD",            "27"             },
                 { "WANAPARTHY",           "28"             },
                 { "WARANGAL",             "29"             },
                 { "HANUMAKONDA",          "30"             },
                 { "YADADRI BHUVANAGIRI",  "31"             },
                 { "MULUGU",               "32"             },
                 { "NARAYANPET",           "33"             },
                 { "OTHER STATE",          "34"             },
                { "OTHER COUNTRY",     "35"             }


            // Add remaining districts here
        };

        public static string GetDistrictId(string districtName)
        {
            if (string.IsNullOrWhiteSpace(districtName))
                return null!;

            districtName = districtName.Trim().ToUpper();

            return DistrictMap.ContainsKey(districtName)
                ? DistrictMap[districtName]
                : null!;
        }



        // NEW METHOD
        public static List<SelectListItem> GetDistrictList()
        {
            return DistrictMap.Select(x => new SelectListItem
            {
                Text = x.Key,
                Value = x.Key
            }).ToList();
        }
    }
}

