using Dapper;
using Newtonsoft.Json;
using Npgsql;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StarPOS_WebAPI.Models.Repository
{
    public class DailySummaryRepository
    {
        private readonly string _connectionString;

		//private DateTime _dateFrom;
  //      private DateTime _dateTo;
		//private int[] _locations;
		//private int[] _terminals;

        public DailySummaryRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

		private string GetDynamicQuery(DateTime dateFrom, DateTime dateTo, int[] locations, int[] terminals)
		{
            return $@"";
		}
        private const string TestQueryString = @"SELECT
			COALESCE(RecordType, 0.0) as RecordType,
			COALESCE(TypeDesc, 'N/A') as TypeDesc,
			COALESCE(ShiftId, 0.0) as ShiftId,
			COALESCE(POS_PriceLvl_Media, 0.0) as POS_PriceLvl_Media,
			COALESCE(sum(amount), 0.0) as amount,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_ldesc, 'N/A') as sd_sdesc,
			COALESCE(POS_PriceLvl_Media_Lbl, 'N/A') as POS_PriceLvl_Media_Lbl
			FROM (
			SELECT
			COALESCE(2, 0.0)  AS recordtype,
			COALESCE('Total Sales:', 'N/A')  as typedesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(posgr_id, 0.0) AS pos_priceLvl_media,
			COALESCE(SUM(jrn_line_value), 0.0) AS amount,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE(posgr_ldesc, 'N/A') as POS_PriceLvl_Media_lbl
			FROM journal, stock, pos_group, shift, location, ecrdetails
			WHERE jrn_line_type in ('S1','S2','M1','S7')
			AND jrn_line_flags NOT LIKE '%D%'
			AND jrn_line_flags NOT LIKE '%P%'
			AND jrn_line_flags NOT LIKE '%s%'
			AND jrn_line_flags NOT LIKE '%R%'
			AND jrn_ID1 = stk_id
			AND stk_pos_group = posgr_id
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, pos_pricelvl_media, sd_ldesc, sd_sdesc, POS_PriceLvl_Media_Lbl
			UNION ALL
			SELECT
			COALESCE(6, 0.0) AS recordtype,
			COALESCE('Promo/Disc Total:', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(SUM(jrn_line_value), 0.0) AS amount,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Discounts', 'N/A')  AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, location, ecrdetails
			WHERE jrn_line_type IN ('S1','S2','M1','S7') AND jrn_line_flags LIKE '%D%'
			AND jrn_line_flags NOT LIKE '%R%'
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, sd_ldesc, sd_sdesc
			UNION ALL
			SELECT
			COALESCE(6, 0.0) AS recordtype,
			COALESCE('Promo/Disc Total:', 'N/A') AS typeDesc,
			COALESCE(sd_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(0, 0.0) AS amount,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Discounts', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM shift
			WHERE sd_datedeleted IS NULL
			UNION ALL
			SELECT
			COALESCE(0, 0.0) AS recordtype,
			COALESCE('Shift', 'N/A') AS typeDesc,
			COALESCE(sd_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(0, 0.0) AS amount,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Shift', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM shift
			WHERE sd_datedeleted IS NULL
			UNION ALL
			SELECT
			COALESCE(6, 0.0) as rectype,
			COALESCE('Promo/Disc Total:', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(SUM(jrn_line_value), 0.0) as amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Surcharges', 'N/A')  AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, location, ecrdetails
			WHERE jrn_line_type IN ('S1','S2','M1','S7') AND jrn_line_flags LIKE '%s%' AND jrn_line_flags NOT LIKE '%D%'
			AND jrn_line_flags NOT LIKE '%R%'
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, sd_ldesc, sd_sdesc
			UNION ALL
			SELECT
			COALESCE(6, 0.0) as rectype,
			COALESCE('Promo/Disc Total:', 'N/A') AS typeDesc,
			COALESCE(sd_id, 1) as shiftid, 0, 0,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Surcharges', 'N/A')  AS POS_PriceLvl_Media_Lbl
			FROM shift
			WHERE sd_datedeleted IS NULL
			UNION ALL
			SELECT
			COALESCE(6, 0.0) as rectype,
			COALESCE('Promo/Disc Total:', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(SUM(jrn_line_value), 0.0) as amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Promotions', 'N/A')  AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, location, ecrdetails
			WHERE jrn_line_type IN ('S1','S2','M1','S7') AND jrn_line_flags LIKE '%P%' AND jrn_line_flags NOT LIKE '%D%'
			AND jrn_line_flags NOT LIKE '%R%'
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, sd_ldesc, sd_sdesc
			UNION ALL
			SELECT
			COALESCE(6, 0.0) as rectype,
			COALESCE('Promo/Disc Total:', 'N/A') AS typeDesc,
			COALESCE(sd_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(0, 0.0) as amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Promotions', 'N/A')  AS POS_PriceLvl_Media_Lbl
			FROM shift
			WHERE sd_datedeleted IS NULL
			UNION ALL
			SELECT
			COALESCE(8, 0.0) as rectype,
			COALESCE('GST', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(tc_id, 0.0) AS pos_pricelvl_media,
			COALESCE(SUM(jrn_value4), 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE(tc_description, 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, tax_code, location, ecrdetails
			WHERE jrn_line_type = 'T3'
			AND tc_id = jrn_value7
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, tc_id, sd_ldesc, sd_sdesc, tc_description
			UNION ALL
			SELECT
			COALESCE(8, 0.0) as rectype,
			COALESCE('GST', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(tc_id, 0.0) AS pos_pricelvl_media,
			COALESCE(-SUM(jrn_value4), 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('InHouse GST', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, tax_code, location, ecrdetails
			WHERE jrn_line_type = 'TC'
			AND tc_id = jrn_value7
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, tc_id, sd_ldesc, sd_sdesc, tc_description
			UNION ALL
			SELECT
			COALESCE(15, 0.0) as rectype,
			COALESCE('Price Level Totals:', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(jrn_price_level, 0.0) AS pos_pricelvl_media,
			COALESCE(SUM(jrn_line_value), 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE(prclvl_ldesc, 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, price_level, location, ecrdetails
			WHERE jrn_line_type in ('S1','S2','M1','S7')
			AND prclvl_id = jrn_price_level
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, pos_pricelvl_media, sd_ldesc, sd_sdesc, prclvl_ldesc
			UNION ALL
			SELECT
			COALESCE(30, 0.0) as rectype,
			COALESCE('Covers', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(SUM(jrn_value7), 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Covers', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, location, ecrdetails
			WHERE jrn_line_type in ('B2')
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, sd_ldesc, sd_sdesc
			UNION ALL
			SELECT
			COALESCE(30, 0.0) as rectype,
			COALESCE('Covers', 'N/A') AS typeDesc,
			COALESCE(sd_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(0, 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Covers', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM shift
			WHERE sd_datedeleted IS NULL
			UNION ALL
			SELECT
			COALESCE(25, 0.0) as rectype,
			COALESCE('Media Totals:', 'N/A') AS typeDesc ,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(jrn_value7, 0.0) AS pos_pricelvl_media,
			COALESCE(-SUM(jrn_value4), 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE(tnd_ldesc, 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, tenders, location, ecrdetails
			WHERE jrn_line_type in ('T1','T2')
			AND tnd_id = jrn_value7
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, jrn_value7, sd_ldesc, sd_sdesc, tnd_ldesc
			UNION ALL
			SELECT
			COALESCE(27, 0.0) as rectype,
			COALESCE('Media Count', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			count(*) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Media Count', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, tenders, location, ecrdetails
			WHERE jrn_line_type = 'T1'
			AND tnd_id = jrn_value7
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, jrn_value7, sd_ldesc, sd_sdesc
			UNION ALL
			SELECT
			COALESCE(27, 0.0) as rectype,
			COALESCE('Media Count', 'N/A') AS typeDesc,
			COALESCE(sd_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(0, 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Media Count', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM shift
			WHERE sd_datedeleted IS NULL
			UNION ALL
			SELECT
			COALESCE(28, 0.0) as rectype,
			COALESCE('Held Total:', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(SUM(jrn_value4), 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Held Transactions:', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, location, ecrdetails
			WHERE jrn_line_type in ('Z1', 'R1', 'L7', 'K2', 'T9')
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, sd_ldesc, sd_sdesc
			UNION ALL
			SELECT
			COALESCE(28, 0.0) as rectype,
			COALESCE('Held Total:', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(SUM(jrn_value4), 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Rounding:', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, location, ecrdetails
			WHERE jrn_line_type in ('T5')
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, sd_ldesc, sd_sdesc
			UNION ALL
			SELECT
			COALESCE(28, 0.0) as rectype,
			COALESCE('Held Total:', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(SUM(jrn_value4), 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Paid Out:', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, location, ecrdetails
			WHERE jrn_line_type in ('T4')
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, sd_ldesc, sd_sdesc
			UNION ALL
			SELECT
			COALESCE(28, 0.0) as rectype,
			COALESCE('Held Total:', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(SUM(jrn_value4), 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Pick Up:', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, location, ecrdetails
			WHERE jrn_line_type = 'TK'
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, sd_ldesc, sd_sdesc
			UNION ALL
			SELECT
			COALESCE(28, 0.0) as rectype,
			COALESCE('Held Total:', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(SUM(jrn_value4), 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Paid In:', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, location, ecrdetails
			WHERE jrn_line_type in ('TI')
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, sd_ldesc, sd_sdesc
			UNION ALL
			SELECT
			COALESCE(28, 0.0) as rectype,
			COALESCE('Held Total:', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(jrn_value7, 0.0) AS pos_pricelvl_media,
			COALESCE(-SUM(jrn_value4), 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			'Recd On Acct (' || COALESCE(tnd_ldesc, 'N/A') || ')' AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, tenders, location, ecrdetails
			WHERE jrn_line_type in ('T1','T2')
			AND tnd_id = jrn_value7
			AND jrn_line_flags like '%A%'
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, jrn_value7, sd_ldesc, sd_sdesc, tnd_ldesc
			UNION ALL
			SELECT
			COALESCE(28, 0.0) as rectype,
			COALESCE('Held Total:', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(jrn_value7, 0.0) AS pos_pricelvl_media,
			COALESCE(SUM(jrn_value5), 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Recd On Acct (MEMBER)', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, location, ecrdetails
			WHERE jrn_line_type = 'AM'
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, jrn_value7, sd_ldesc, sd_sdesc
			UNION ALL
			SELECT
			COALESCE(28, 0.0) as rectype,
			COALESCE('Held Total:', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(SUM(jrn_value4), 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Giftcard Vouchers Sold', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, location, ecrdetails
			WHERE jrn_line_type = 'AM'
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, jrn_value7, sd_ldesc, sd_sdesc
			UNION ALL
			SELECT
			COALESCE(28, 0.0) as rectype,
			COALESCE('Held Total:', 'N/A') AS typeDesc,
			COALESCE(jrn_shift_id, 1) as shiftid,
			COALESCE(0, 0.0) AS pos_pricelvl_media,
			COALESCE(SUM(jrn_value4), 0.0) AS amt,
			COALESCE(sd_ldesc, 'N/A') as sd_ldesc,
			COALESCE(sd_sdesc, 'N/A') as sd_sdesc,
			COALESCE('Giftcard Vouchers Sold', 'N/A') AS POS_PriceLvl_Media_Lbl
			FROM journal, shift, location, ecrdetails
			WHERE jrn_line_type = 'GC'
			AND (jrn_shift_id is null or sd_id = jrn_shift_id)
			AND jrn_trans_date BETWEEN @DATEFROM AND @DATETO
			AND jrn_location = ld_id
			AND jrn_term_id = ecr_id
			AND LOCATION.LD_ID = ANY(:LOCATIONS)
			AND ECRDETAILS.ECR_ID = ANY(:TERMINALS)
			GROUP BY jrn_shift_id, sd_ldesc, sd_sdesc
			) AS summary
			GROUP BY RecordType, TypeDesc, ShiftId, POS_PriceLvl_Media, sd_ldesc, sd_sdesc, POS_PriceLvl_Media_Lbl
			ORDER BY RecordType, ShiftId, POS_PriceLvl_Media;";

       
        
        public async Task<IEnumerable<DailySummaryData>> GetDailySummaryAsync(
			string? dateFrom,
			string? dateTo,
			int[]? locations,
			int[]? terminals)

        {

            using var connection = new NpgsqlConnection(_connectionString);

			//int[] locationIds;
			//int[] terminalIds;

			//locationIds = locations.ToArray();
			//terminalIds = terminals.ToArray();

			if (!DateTime.TryParseExact(dateFrom, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedFromDate))
				throw new ArgumentException("Invalid date format for fromDate. Expected yyyy-MM-dd.");

			if (!DateTime.TryParseExact(dateTo, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedToDate))
				throw new ArgumentException("Invalid date format for toDate. Expected yyyy-MM-dd.");


			var parameters = new
			{
				dateFrom = parsedFromDate,
				dateTo = parsedToDate,
				locations,
				terminals
			};

			//Console.WriteLine($"Parameters: {JsonConvert.SerializeObject(parameters)}");

			//return await connection.QueryAsync<DailySummaryData>(SelectString, parameters);

			try
            {
				//var formattedDateFrom = dateFrom.ToString("yyyy-MM-dd");
				//var formattedDateTo = dateTo.ToString("yyyy-MM-dd");
    //            var selectedLocationsArray = locations.Any() ? locations : new int[] { -1 };
				//var selectedTerminalsArray = terminals.Any() ? terminals : new int[] { -1 };
                //var query = GetDynamicQuery(formattedDateFrom, formattedDateTo, selectedLocationsArray, selectedTerminalsArray);
                var result = await connection.QueryAsync<DailySummaryData>(TestQueryString, parameters);
                Console.WriteLine($"Raw Results: {JsonConvert.SerializeObject(result)}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing query: {ex.Message}");
                throw;
            }
        }
    }
}

