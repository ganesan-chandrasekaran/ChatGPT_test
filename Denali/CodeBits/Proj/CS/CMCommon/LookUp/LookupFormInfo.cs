/*****************************************************************************
 *
 *  (C) Copyright 2003-2026 Cougar Mountain Software
 *  All Rights reserved.
 *
 *  This program is an unpublished copyrighted work which is proprietary to
 *  Cougar Mountain Software and contains confidential information that is not
 *  to be reproduced or disclosed to any other person or entity without prior
 *  written consent from Cougar Mountain Software in each and every instance.
 *
 *  WARNING:  Unauthorized reproduction of this program as well as
 *  unauthorized preparation of derivative works based upon the program or
 *  distribution of copies by sale, rental, lease or lending are violations
 *  of federal copyright laws and state trade secret laws, punishable by
 *  civil and criminal penalties.
 *
 ******************************************************************************/

using CMCommon.Enumerators;
using System.Xml.Linq;
using CMCommon;
using CMCommon.Attributes;

namespace CMCommon.Lookup.LookupDictionary
{
    /// <summary>
    ///
    /// </summary>
    public class LookupFormInfo
    {
        #region Constructor ======================================================

        /// <summary>
        ///
        /// </summary>
        /// <param name="captionID"></param>
        /// <param name="headerID"></param>
        /// <param name="viewSecurity"></param>
        /// <param name="addSecurity"></param>
        /// <param name="columnXML"></param>
        protected LookupFormInfo(
            string captionID,
            string headerID,
            bool viewSecurity,
            bool addSecurity,
            string columnXML)
        {
            CaptionID = captionID;
            HeaderID = headerID;
            ViewSecurity = viewSecurity;
            AddSecurity = addSecurity;
            ColumnXML = columnXML;

            var xe = XElement.Parse(columnXML);
            xe = Xml.Child(xe, "GENERALINFO");
            Module = Xml.Enum<Module, CodeAttribute>(xe, "strModule", Module.Invalid);
        }

        #endregion

        #region GetLookupInfo - Generated code ===================================

        /// <summary>
        ///
        /// </summary>
        /// <param name="lookupID"></param>
        /// <returns></returns>
        public static LookupFormInfo GetLookupInfo(string lookupID)
        {
            switch (lookupID)
            {
                //
                //***WARNING*** ***WARNING*** ***WARNING***
                //
                //DO NOT TOUCH ANY CODE INSIDE THIS SWITCH STATEMENT!  IT IS AUTO-GENERATED FROM THE DICTIONARY.
                //
                //<###AR_LOOKUPDICT_Definition###>
						//<###LKP_AR_ADDITIONAL_DATEAR_LOOKUP_Definition###>
						case "LKP_AR_ADDITIONAL_DATE":
							return new LookupFormInfo(
								"IDS_ADDITIONAL_DATE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_ADDITIONAL_DATE</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_LBL_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>FMTDECU_CUSTNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteAdditionalDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ADDITIONAL_DATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_ADDITIONAL_DATEAR_LOOKUP_Definition###>
												//<###LKP_AR_BATCHCODEAR_LOOKUP_Definition###>
						case "LKP_AR_BATCHCODE":
							return new LookupFormInfo(
								"IDS_AR_BATCH_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_BATCHCODE</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BATCHNUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_IDENTITY</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_BATCHCODEAR_LOOKUP_Definition###>
												//<###LKP_AR_BILLER_CODEAR_LOOKUP_Definition###>
						case "LKP_AR_BILLER_CODE":
							return new LookupFormInfo(
								"IDS_AR_BILLER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_BILLER_CODE</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strBillerCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_BILLER_CODE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_BILLER_CODEAR_LOOKUP_Definition###>
												//<###LKP_AR_CLERK_CODESAR_LOOKUP_Definition###>
						case "LKP_AR_CLERK_CODES":
							return new LookupFormInfo(
								"IDS_AR_CLERK_CODES_LKP_TITLE",
								null,
								si.UserRight.AR.Options.Codes.ARClerk,
								si.UserRight.AR.Options.Codes.ARClerk,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_CLERK_CODES</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strARClerk</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_CLERK_CODESAR_LOOKUP_Definition###>
												//<###LKP_AR_CODEAR_LOOKUP_Definition###>
						case "LKP_AR_CODE":
							return new LookupFormInfo(
								"IDS_IN_CODE_LOOKUP",
								null,
								si.UserRight.AR.Options.Codes.ARCodes,
								si.UserRight.AR.Options.Codes.ARCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_CODE</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strARCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_CODEAR_LOOKUP_Definition###>
												//<###LKP_AR_COLLECTION_STATUSAR_LOOKUP_Definition###>
						case "LKP_AR_COLLECTION_STATUS":
							return new LookupFormInfo(
								"IDS_COLLECTION_STATUS_CODE_LOOKUP",
								null,
								si.UserRight.AR.Options.Codes.CollectionStatus,
								si.UserRight.AR.Options.Codes.CollectionStatus,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_COLLECTION_STATUS</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strCollectionStatusCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COLL_STATUS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_COLLECTION_STATUSAR_LOOKUP_Definition###>
												//<###LKP_AR_CONTACTS_DEPARTMENTAR_LOOKUP_Definition###>
						case "LKP_AR_CONTACTS_DEPARTMENT":
							return new LookupFormInfo(
								"IDS_AR_CONTACTS_DEPARTMENT_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_CONTACTS_DEPARTMENT</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strContactDepartmentCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DEPARTMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strContactDepartmentCodeDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_CONTACTS_DEPARTMENTAR_LOOKUP_Definition###>
												//<###LKP_AR_CONTACTS_FIRST_NAMEAR_LOOKUP_Definition###>
						case "LKP_AR_CONTACTS_FIRST_NAME":
							return new LookupFormInfo(
								"IDS_AR_CONTACTS_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_CONTACTS_FIRST_NAME</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strContactFirstName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FIRST_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strContactLastName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LAST_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER1</ResourceID></COLUMNINFO><COLUMNINFO><strField>strContactDepartmentCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DEPARTMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>intContactID</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ID</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_CONTACTS_FIRST_NAMEAR_LOOKUP_Definition###>
												//<###LKP_AR_CONTACTS_LAST_NAMEAR_LOOKUP_Definition###>
						case "LKP_AR_CONTACTS_LAST_NAME":
							return new LookupFormInfo(
								"IDS_AR_CONTACTS_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_CONTACTS_LAST_NAME</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strContactLastName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LAST_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strContactFirstName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FIRST_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER1</ResourceID></COLUMNINFO><COLUMNINFO><strField>strContactDepartmentCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DEPARTMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>intContactID</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ID</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_CONTACTS_LAST_NAMEAR_LOOKUP_Definition###>
												//<###LKP_AR_CUSTOMERAR_LOOKUP_Definition###>
						case "LKP_AR_CUSTOMER":
							return new LookupFormInfo(
								"IDS_MASTER_CUSTOMER_LOOKUP",
								null,
								si.UserRight.AR.Customer.CustomerMaster.ViewCustomer,
								si.UserRight.AR.Customer.CustomerMaster.AddEditCustomer,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_CUSTOMER</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strContact</strField><intMaxFieldWidth>101</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CONTACT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strARCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strType</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>curCreditLimit</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strPhone</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GBF_CPN_LBL_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_TOTALDUE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAddress1</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_ADDRESS1</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCity</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strProvince</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_STATEPROVINCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPostalCode</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_ZIPPOSTALCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strEMailAddress</strField><intMaxFieldWidth>80</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_BANK_ACCOUNT_EMAIL</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_CUSTOMERAR_LOOKUP_Definition###>
												//<###LKP_AR_CUSTOMER_1000005AR_LOOKUP_Definition###>
						case "LKP_AR_CUSTOMER_1000005":
							return new LookupFormInfo(
								"IDS_MASTER_CUSTOMER_LOOKUP",
								null,
								si.UserRight.AR.Customer.CustomerMaster.ViewCustomer,
								si.UserRight.AR.Customer.CustomerMaster.AddEditCustomer,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_CUSTOMER_1000005</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strContact</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CONTACT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strARCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strType</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>curCreditLimit</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strPhone</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GBF_CPN_LBL_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_TOTALDUE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAddress1</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LINE_1</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCity</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strProvince</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPostalCode</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ZIP</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_CUSTOMER_1000005AR_LOOKUP_Definition###>
												//<###LKP_AR_CUSTOMER_ADDRESSESAR_LOOKUP_Definition###>
						case "LKP_AR_CUSTOMER_ADDRESSES":
							return new LookupFormInfo(
								"IDS_MULTIPLE_SHIP_ADDR_LKP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_CUSTOMER_ADDRESSES</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXCLUDECOMPANYNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strContact</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CONTACT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAddress1</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_ADDRESS1</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCity</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_CUSTOMER_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>intCntr</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AR_CUSTOMER_ADDRESSESAR_LOOKUP_Definition###>
												//<###LKP_AR_CUSTOMER_NAMEAR_LOOKUP_Definition###>
						case "LKP_AR_CUSTOMER_NAME":
							return new LookupFormInfo(
								"IDS_MASTER_CUSTOMER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_CUSTOMER_NAME</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strContact</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>45</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXCLUDECOMPANYNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strARCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strType</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AR_CUSTOMER_NAMEAR_LOOKUP_Definition###>
												//<###LKP_AR_CUSTOMER_TRANAR_LOOKUP_Definition###>
						case "LKP_AR_CUSTOMER_TRAN":
							return new LookupFormInfo(
								null,
								null,
								si.UserRight.AR.Customer.CustomerMaster.ViewCustomer,
								si.UserRight.AR.Customer.CustomerMaster.AddEditCustomer,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_CUSTOMER_TRAN</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER1</ResourceID></COLUMNINFO><COLUMNINFO><strField>strName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NAME</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_CUSTOMER_TRANAR_LOOKUP_Definition###>
												//<###LKP_AR_FREQUENCYCODESAR_LOOKUP_Definition###>
						case "LKP_AR_FREQUENCYCODES":
							return new LookupFormInfo(
								"IDS_FREQCODE_LKP_CAPTION",
								null,
								si.UserRight.AR.Options.Codes.FrequencyCodes,
								si.UserRight.AR.Options.Codes.FrequencyCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_FREQUENCYCODES</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCYCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AR_FREQUENCYCODESAR_LOOKUP_Definition###>
												//<###LKP_AR_LEASED_SERIALNOAR_LOOKUP_Definition###>
						case "LKP_AR_LEASED_SERIALNO":
							return new LookupFormInfo(
								"FMTDEDN_SERIALNBR",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_LEASED_SERIALNO</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strSerialNum</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>FMTDEDN_SERIALNBR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CTRL_CUSTOMER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CTRL_STOCK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_LEASED_SERIALNOAR_LOOKUP_Definition###>
												//<###LKP_AR_LEASED_STOCKAR_LOOKUP_Definition###>
						case "LKP_AR_LEASED_STOCK":
							return new LookupFormInfo(
								"IDS_CTRL_STOCK",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_LEASED_STOCK</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CTRL_STOCK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_CUSTOMER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MLI_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSerialNum</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>FMTDEDN_SERIALNBR</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_LEASED_STOCKAR_LOOKUP_Definition###>
												//<###LKP_AR_MASTERHISTORYAR_LOOKUP_Definition###>
						case "LKP_AR_MASTERHISTORY":
							return new LookupFormInfo(
								"IDS_AR_HISTORY",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_MASTERHISTORY</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strTranCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>6</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXCLUDECODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>8</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSourceDocument</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SOURCE_DOC1</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>24</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER1</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bolIsCash</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>8</intFormatType><intWidth>6</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CASH</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMT_REMAINING</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAppliedDiscAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TOTAL_AMT_REMAINING</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_MASTERHISTORYAR_LOOKUP_Definition###>
												//<###LKP_AR_NAMEAR_LOOKUP_Definition###>
						case "LKP_AR_NAME":
							return new LookupFormInfo(
								"IDS_MASTER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_NAME</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXCLUDECOMPANYNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NUMBER</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_NAMEAR_LOOKUP_Definition###>
												//<###LKP_AR_OPEN_ITEMAR_LOOKUP_Definition###>
						case "LKP_AR_OPEN_ITEM":
							return new LookupFormInfo(
								"IDS_LKP_OPEN_ITEM",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_OPEN_ITEM</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strSourceDocument</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SOURCE_DOC1</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTranCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTermsCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TERMS2</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMT_REMAINING2</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDiscountCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strSalesPerson</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intHistoryUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTableUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AR_OPEN_ITEMAR_LOOKUP_Definition###>
												//<###LKP_AR_OPEN_PAYMENTAR_LOOKUP_Definition###>
						case "LKP_AR_OPEN_PAYMENT":
							return new LookupFormInfo(
								"IDS_LKP_OPEN_ITEM",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_OPEN_PAYMENT</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strSourceDocument</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SOURCE_DOC1</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTranCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_CODE1</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTermsCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>8</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TERMS2</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMT_REMAINING2</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDiscountCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSalesPerson</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>intHistoryUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTableUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AR_OPEN_PAYMENTAR_LOOKUP_Definition###>
												//<###LKP_AR_OPEN_PAYMENT_BRAR_LOOKUP_Definition###>
						case "LKP_AR_OPEN_PAYMENT_BR":
							return new LookupFormInfo(
								"IDS_LKP_OPEN_ITEM",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_OPEN_PAYMENT_BR</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strSourceDocument</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SOURCE_DOC1</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTranCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_CODE1</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTermsCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TERMS2</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMT_REMAINING2</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDiscountCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSalesPerson</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytCheckStatus</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>intTableUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AR_OPEN_PAYMENT_BRAR_LOOKUP_Definition###>
												//<###LKP_AR_OPEN_TRANS_TYPEAR_LOOKUP_Definition###>
						case "LKP_AR_OPEN_TRANS_TYPE":
							return new LookupFormInfo(
								"IDS_LKP_OPEN_ITEM",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_OPEN_TRANS_TYPE</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strSourceDocument</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SOURCE_DOC1</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTranCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_CODE1</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTermsCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TERMS2</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMT_REMAINING2</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDiscountCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strSalesPerson</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDepartmentCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intHistoryUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTableUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AR_OPEN_TRANS_TYPEAR_LOOKUP_Definition###>
												//<###LKP_AR_PREPAID_EXPIRATION_DATEAR_LOOKUP_Definition###>
						case "LKP_AR_PREPAID_EXPIRATION_DATE":
							return new LookupFormInfo(
								"IDS_EXPIRATIONDATE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_PREPAID_EXPIRATION_DATE</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>dteEndDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXPIRATIONDATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CTRL_CUSTOMER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strType</strField><intMaxFieldWidth>30</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_PREPAID_EXPIRATION_DATEAR_LOOKUP_Definition###>
												//<###LKP_AR_PREPAID_NON_INV_CODEAR_LOOKUP_Definition###>
						case "LKP_AR_PREPAID_NON_INV_CODE":
							return new LookupFormInfo(
								"IDS_AR_NON_INV_CODE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_PREPAID_NON_INV_CODE</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strNonInvCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_NON_INV_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_PREPAID_NON_INV_CODEAR_LOOKUP_Definition###>
												//<###LKP_AR_PREPAID_TYPEAR_LOOKUP_Definition###>
						case "LKP_AR_PREPAID_TYPE":
							return new LookupFormInfo(
								"IDS_AR_PREPAID_SERVICE_TYPE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_PREPAID_TYPE</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strType</strField><intMaxFieldWidth>30</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PREPAID_SERVICE_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strNonInvCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_NON_INV_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_PREPAID_TYPEAR_LOOKUP_Definition###>
												//<###LKP_AR_RECURRINGCODESAR_LOOKUP_Definition###>
						case "LKP_AR_RECURRINGCODES":
							return new LookupFormInfo(
								"IDS_AR_RECURRING_CHARGE",
								null,
								si.UserRight.AR.Options.Codes.Recurring,
								si.UserRight.AR.Options.Codes.Recurring,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_RECURRINGCODES</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>intIDRecurring</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strSourceDocument</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SOURCE_DOCUMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_LBL_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTranCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AR_RECURRINGCODESAR_LOOKUP_Definition###>
												//<###LKP_AR_SALESPERSONCODEAR_LOOKUP_Definition###>
						case "LKP_AR_SALESPERSONCODE":
							return new LookupFormInfo(
								"IDS_SALESPERSONCODELOOKUP",
								null,
								si.UserRight.AR.Options.Codes.SalesPerson,
								si.UserRight.AR.Options.Codes.SalesPerson,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_SALESPERSONCODE</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strSalesPerson</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SALESPERSONCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_SALESPERSONCODEAR_LOOKUP_Definition###>
												//<###LKP_AR_SHIPVIAAR_LOOKUP_Definition###>
						case "LKP_AR_SHIPVIA":
							return new LookupFormInfo(
								"IDS_SHIP_VIA_CODE_LOOKUP",
								null,
								si.UserRight.AR.Customer.CustomerMaster.ViewCustomer,
								si.UserRight.AR.Customer.CustomerMaster.AddEditCustomer,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_SHIPVIA</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strShipViaCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_SHIP_VIA_CODE_LABEL</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_SHIPVIAAR_LOOKUP_Definition###>
												//<###LKP_AR_TERMS_HEADERAR_LOOKUP_Definition###>
						case "LKP_AR_TERMS_HEADER":
							return new LookupFormInfo(
								"IDS_AR_TERMS_CODE_LOOKUP",
								null,
								si.UserRight.AR.Options.Codes.Terms,
								si.UserRight.AR.Options.Codes.Terms,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_TERMS_HEADER</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strTermsCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXCLUDECODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_TERMS_HEADERAR_LOOKUP_Definition###>
												//<###LKP_AR_TRANS_NUMBERAR_LOOKUP_Definition###>
						case "LKP_AR_TRANS_NUMBER":
							return new LookupFormInfo(
								"IDS_GL_TRANSACTION_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_TRANS_NUMBER</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER1</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTranCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_DESC</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_TRANS_NUMBERAR_LOOKUP_Definition###>
												//<###LKP_AR_TRANSCODEAR_LOOKUP_Definition###>
						case "LKP_AR_TRANSCODE":
							return new LookupFormInfo(
								"IDS_IN_TRANSACTION_CODE_LOOKUP",
								null,
								si.UserRight.AR.Options.Codes.Transaction,
								si.UserRight.AR.Options.Codes.Transaction,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_TRANSCODE</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strTranCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANSACTION_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strGLKey</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_KEY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_ACCOUNT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_TRANSCODEAR_LOOKUP_Definition###>
												//<###LKP_AR_TRANSCODE_CHARGESAR_LOOKUP_Definition###>
						case "LKP_AR_TRANSCODE_CHARGES":
							return new LookupFormInfo(
								"IDS_IN_TRANSACTION_CODE_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_TRANSCODE_CHARGES</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strTranCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANSACTION_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strGLKey</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_KEY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_ACCOUNT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_TRANSCODE_CHARGESAR_LOOKUP_Definition###>
												//<###LKP_AR_TRANSCODE_FOR_FINANCEAR_LOOKUP_Definition###>
						case "LKP_AR_TRANSCODE_FOR_FINANCE":
							return new LookupFormInfo(
								"IDS_IN_TRANSACTION_CODE_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_TRANSCODE_FOR_FINANCE</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strTranCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANSACTION_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strGLKey</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_KEY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_ACCOUNT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_TRANSCODE_FOR_FINANCEAR_LOOKUP_Definition###>
												//<###LKP_AR_TRANSCODE_RESTRICTEDAR_LOOKUP_Definition###>
						case "LKP_AR_TRANSCODE_RESTRICTED":
							return new LookupFormInfo(
								"IDS_IN_TRANSACTION_CODE_LOOKUP",
								null,
								si.UserRight.AR.Options.Codes.Transaction,
								si.UserRight.AR.Options.Codes.Transaction,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_TRANSCODE_RESTRICTED</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strTranCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANSACTION_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strGLKey</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_KEY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_ACCOUNT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_TRANSCODE_RESTRICTEDAR_LOOKUP_Definition###>
												//<###LKP_AR_TYPEAR_LOOKUP_Definition###>
						case "LKP_AR_TYPE":
							return new LookupFormInfo(
								"IDS_AR_TYPE_LKP",
								null,
								si.UserRight.AR.Options.Codes.ARType,
								si.UserRight.AR.Options.Codes.ARType,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_TYPE</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strARType</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_TYPEAR_LOOKUP_Definition###>
												//<###LKP_AR_UDF1AR_LOOKUP_Definition###>
						case "LKP_AR_UDF1":
							return new LookupFormInfo(
								"IDS_LBL_LKP_UDF1",
								null,
								si.UserRight.AR.Options.Codes.UserDefinedField1,
								si.UserRight.AR.Options.Codes.UserDefinedField1,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_UDF1</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strUDFCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_UDF1</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytUDFType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_UDF1AR_LOOKUP_Definition###>
												//<###LKP_AR_UDF2AR_LOOKUP_Definition###>
						case "LKP_AR_UDF2":
							return new LookupFormInfo(
								"IDS_LBL_LKP_UDF2",
								null,
								si.UserRight.AR.Options.Codes.UserDefinedField2,
								si.UserRight.AR.Options.Codes.UserDefinedField2,
								"<ROOT><GENERALINFO><strLookup>LKP_AR_UDF2</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strUDFCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_UDF2</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytUDFType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AR_UDF2AR_LOOKUP_Definition###>
												//<###LKP_GEN_RECURRINGAR_LOOKUP_Definition###>
						case "LKP_GEN_RECURRING":
							return new LookupFormInfo(
								"IDS_AR_RECURRING_CHARGE",
								null,
								si.UserRight.AR.Options.Codes.Recurring,
								si.UserRight.AR.Options.Codes.Recurring,
								"<ROOT><GENERALINFO><strLookup>LKP_GEN_RECURRING</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>intIDRecurring</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>33</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_LBL_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSourceDocument</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>33</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SOURCE_DOCUMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>33</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCYCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTranCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_GEN_RECURRINGAR_LOOKUP_Definition###>
												//<###LKP_OE_POS_HISTORYAR_LOOKUP_Definition###>
						case "LKP_OE_POS_HISTORY":
							return new LookupFormInfo(
								"IDS_CUSTOMER_HISTORY_INFORMATION",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_OE_POS_HISTORY</strLookup><strModule>AR</strModule></GENERALINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>9</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_PROMPT_ITEM</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>decQuantityShipped</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_QUANTITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>curUnitPrice</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_PRICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curExtendedPrice</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_EXTENDED_PRICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intDetailNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_OE_POS_HISTORYAR_LOOKUP_Definition###>
						//</###AR_LOOKUPDICT_Definition###>


                //<###GL_LOOKUPDICT_Definition###>
						//<###LKP_GL_ACCOUNTGL_LOOKUP_Definition###>
						case "LKP_GL_ACCOUNT":
							return new LookupFormInfo(
								"IDS_GLMASTER_LOOKUP",
								null,
								si.UserRight.GL.Account.AccountMaster.ViewAccount,
								si.UserRight.GL.Account.AccountMaster.AddEditAccount,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_ACCOUNT</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>5</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ACCOUNTNUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytClassification</strField><intMaxFieldWidth>5</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CLASSIFICATION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_ACCOUNTGL_LOOKUP_Definition###>
												//<###LKP_GL_ADVANCEDFILTERCODESGL_LOOKUP_Definition###>
						case "LKP_GL_ADVANCEDFILTERCODES":
							return new LookupFormInfo(
								"IDS_GL_LOOKUP_ADVANCE_FILTER_CODE",
								null,
								si.UserRight.GL.Options.Codes.AdvancedFilterCodes,
								si.UserRight.GL.Options.Codes.AdvancedFilterCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_ADVANCEDFILTERCODES</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STRING_FILTER_CODE_FIELD</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_ADVANCEDFILTERCODESGL_LOOKUP_Definition###>
												//<###LKP_GL_ADVREPORTGROUPCODESGL_LOOKUP_Definition###>
						case "LKP_GL_ADVREPORTGROUPCODES":
							return new LookupFormInfo(
								"IDS_GL_ADVREPORTGROUPCODES_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_ADVREPORTGROUPCODES</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strReportGroup</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REPORT_GROUP</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_ADVREPORTGROUPCODESGL_LOOKUP_Definition###>
												//<###LKP_GL_ALLOCATIONGL_LOOKUP_Definition###>
						case "LKP_GL_ALLOCATION":
							return new LookupFormInfo(
								"IDS_GL_ALLOCATIONLOOKUP",
								null,
								si.UserRight.GL.Options.Codes.AllocationCodes,
								si.UserRight.GL.Options.Codes.AllocationCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_ALLOCATION</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strAllocationCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ALLOCATIONCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>5</intFormatType><intWidth>55</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ACCOUNTNUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCYCODE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_ALLOCATIONGL_LOOKUP_Definition###>
												//<###LKP_GL_BATCHCODEGL_LOOKUP_Definition###>
						case "LKP_GL_BATCHCODE":
							return new LookupFormInfo(
								"IDS_GL_BATCHLOOKUP",
								null,
								si.UserRight.GL.Journal.BatchControl.SetupBatch,
								si.UserRight.GL.Journal.BatchControl.SetupBatch,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_BATCHCODE</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_IDENTITY</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_BATCHCODEGL_LOOKUP_Definition###>
												//<###LKP_GL_BUDGETCODESGL_LOOKUP_Definition###>
						case "LKP_GL_BUDGETCODES":
							return new LookupFormInfo(
								"IDS_GL_BUDGETCODES_LOOKUP",
								null,
								si.UserRight.GL.Account.GlobalBudgetUpdate,
								si.UserRight.GL.Account.GlobalBudgetUpdate,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_BUDGETCODES</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strBudgetCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BUDGET_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_BUDGETCODESGL_LOOKUP_Definition###>
												//<###LKP_GL_BUDGETCODES_ACCOUNTGL_LOOKUP_Definition###>
						case "LKP_GL_BUDGETCODES_ACCOUNT":
							return new LookupFormInfo(
								"IDS_GL_BUDGETCODES_LOOKUP",
								null,
								si.UserRight.GL.Account.GlobalBudgetUpdate,
								si.UserRight.GL.Account.GlobalBudgetUpdate,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_BUDGETCODES_ACCOUNT</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strBudgetCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BUDGET_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_BUDGETCODES_ACCOUNTGL_LOOKUP_Definition###>
												//<###LKP_GL_COSTCENTERSGL_LOOKUP_Definition###>
						case "LKP_GL_COSTCENTERS":
							return new LookupFormInfo(
								"IDS_COST_CENTER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_COSTCENTERS</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strCostCenter</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST_CENTER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strNotes</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NOTES</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_COSTCENTERSGL_LOOKUP_Definition###>
												//<###LKP_GL_FREQUENCYCODESGL_LOOKUP_Definition###>
						case "LKP_GL_FREQUENCYCODES":
							return new LookupFormInfo(
								"IDS_FREQCODE_LKP_CAPTION",
								null,
								si.UserRight.GL.Options.Codes.FrequencyCodes,
								si.UserRight.GL.Options.Codes.FrequencyCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_FREQUENCYCODES</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCYCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_GL_FREQUENCYCODESGL_LOOKUP_Definition###>
												//<###LKP_GL_FUNDGL_LOOKUP_Definition###>
						case "LKP_GL_FUND":
							return new LookupFormInfo(
								"IDS_CAPTION_GL_FUND_NUMBER_LOOKUP",
								null,
								si.UserRight.GL.Options.SetupFund,
								si.UserRight.GL.Options.SetupFund,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_FUND</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strFundCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FUNDNUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytFundType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FUND_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteLastProcessed</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LAST_PROCESSED</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_FUNDGL_LOOKUP_Definition###>
												//<###LKP_GL_INTERFACE_KEYGL_LOOKUP_Definition###>
						case "LKP_GL_INTERFACE_KEY":
							return new LookupFormInfo(
								"IDS_GL_INTERFACE_KEYS_LKP",
								null,
								si.UserRight.GL.Options.InterfaceCodes,
								si.UserRight.GL.Options.InterfaceCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_INTERFACE_KEY</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strGLKeyCode</strField><intMaxFieldWidth>18</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_KEY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_INTERFACE_KEYGL_LOOKUP_Definition###>
												//<###LKP_GL_KEYSGL_LOOKUP_Definition###>
						case "LKP_GL_KEYS":
							return new LookupFormInfo(
								"IDS_GL_INTERFACELOOKUP",
								null,
								si.UserRight.GL.Options.InterfaceCodes,
								si.UserRight.GL.Options.InterfaceCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_KEYS</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strGLKeyCode</strField><intMaxFieldWidth>18</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>33</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXCLUDECODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>67</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_KEYSGL_LOOKUP_Definition###>
												//<###LKP_GL_MASGL_LOOKUP_Definition###>
						case "LKP_GL_MAS":
							return new LookupFormInfo(
								"IDS_GLMASTER_LOOKUP",
								null,
								si.UserRight.GL.Account.AccountMaster.ViewAccount,
								si.UserRight.GL.Account.AccountMaster.AddEditAccount,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_MAS</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>5</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_ACCOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_MASGL_LOOKUP_Definition###>
												//<###LKP_GL_MASTERDETAILHISTORYGL_LOOKUP_Definition###>
						case "LKP_GL_MASTERDETAILHISTORY":
							return new LookupFormInfo(
								null,
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_MASTERDETAILHISTORY</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPostingRef</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>19</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REFERENCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDetailDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>24</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_DETAILDESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>curLKP_Amount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>17</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>bolCredit</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>7</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MASTER_CR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSourceModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_SRC</ResourceID></COLUMNINFO><COLUMNINFO><strField>intID</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_GL_MASTERDETAILHISTORYGL_LOOKUP_Definition###>
												//<###LKP_GL_POSTEDDETAILGL_LOOKUP_Definition###>
						case "LKP_GL_POSTEDDETAIL":
							return new LookupFormInfo(
								"IDS_GL_POSTED_DETAIL_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_POSTEDDETAIL</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>intID</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_POSTED_DETAIL_LOOKUP</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPostingRef</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REFERENCE_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>5</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ACCOUNT_NO</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_POSTEDDETAILGL_LOOKUP_Definition###>
												//<###LKP_GL_RETAINEDEARNINGSGL_LOOKUP_Definition###>
						case "LKP_GL_RETAINEDEARNINGS":
							return new LookupFormInfo(
								"IDS_GLMASTER_LOOKUP",
								null,
								si.UserRight.GL.Account.AccountMaster.ViewAccount,
								si.UserRight.GL.Account.AccountMaster.AddEditAccount,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_RETAINEDEARNINGS</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>5</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ACCOUNTNUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_RETAINEDEARNINGSGL_LOOKUP_Definition###>
												//<###LKP_GL_SEGMENTGL_LOOKUP_Definition###>
						case "LKP_GL_SEGMENT":
							return new LookupFormInfo(
								"IDS_SEGMENT_LOOKUP_TITLE",
								"IDS_SEGMENT_LOOKUP_HEADER",
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_SEGMENT</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strSegment</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>100</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_SEGMENTGL_LOOKUP_Definition###>
												//<###LKP_GL_TRANSACTIONGL_LOOKUP_Definition###>
						case "LKP_GL_TRANSACTION":
							return new LookupFormInfo(
								"IDS_GL_TRANSACTION_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_TRANSACTION</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>17</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPostingReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>33</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REFERENCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_TRANSACTIONGL_LOOKUP_Definition###>
												//<###LKP_GL_USERDEFINEDCLASSIFICATIONSGL_LOOKUP_Definition###>
						case "LKP_GL_USERDEFINEDCLASSIFICATIONS":
							return new LookupFormInfo(
								"IDS_GL_USERDEFINEDCLASSIFICATIONS_LOOKUP",
								null,
								si.UserRight.GL.Options.Codes.UserDefinedClassifications,
								si.UserRight.GL.Options.Codes.UserDefinedClassifications,
								"<ROOT><GENERALINFO><strLookup>LKP_GL_USERDEFINEDCLASSIFICATIONS</strLookup><strModule>GL</strModule></GENERALINFO><COLUMNINFO><strField>strCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CLASSIFICATION_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_GL_USERDEFINEDCLASSIFICATIONSGL_LOOKUP_Definition###>
						//</###GL_LOOKUPDICT_Definition###>


                //<###IN_LOOKUPDICT_Definition###>
						//<###LKP_AP_SERIALIN_LOOKUP_Definition###>
						case "LKP_AP_SERIAL":
							return new LookupFormInfo(
								"IDS_SERIALNUMBERLOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_SERIAL</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strSerialNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_SERIALNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>curCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ITEM_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_SERIALIN_LOOKUP_Definition###>
												//<###LKP_AP_SERIAL_NON_MLIIN_LOOKUP_Definition###>
						case "LKP_AP_SERIAL_NON_MLI":
							return new LookupFormInfo(
								"IDS_SERIALNUMBERLOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_SERIAL_NON_MLI</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strSerialNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_SERIALNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>curCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ITEM_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_SERIAL_NON_MLIIN_LOOKUP_Definition###>
												//<###LKP_IN_ALL_ALTERNATE_VENDORSIN_LOOKUP_Definition###>
						case "LKP_IN_ALL_ALTERNATE_VENDORS":
							return new LookupFormInfo(
								"IDS_LBL_IN_ALTERNATE_VENDOR",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_ALL_ALTERNATE_VENDORS</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LKP_STOCKNO</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_ALL_ALTERNATE_VENDORSIN_LOOKUP_Definition###>
												//<###LKP_IN_ALL_TMP_ALTERNATE_VENDORSIN_LOOKUP_Definition###>
						case "LKP_IN_ALL_TMP_ALTERNATE_VENDORS":
							return new LookupFormInfo(
								"IDS_LBL_IN_ALTERNATE_VENDOR",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_ALL_TMP_ALTERNATE_VENDORS</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strGUID</strField><intMaxFieldWidth>36</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LKP_STOCKNO</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_ALL_TMP_ALTERNATE_VENDORSIN_LOOKUP_Definition###>
												//<###LKP_IN_ALTERNATE_VENDORIN_LOOKUP_Definition###>
						case "LKP_IN_ALTERNATE_VENDOR":
							return new LookupFormInfo(
								"IDS_LBL_IN_ALTERNATE_VENDOR",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_ALTERNATE_VENDOR</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LKP_STOCKNO</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_ALTERNATE_VENDORIN_LOOKUP_Definition###>
												//<###LKP_IN_ALTERNATE_VENDOR_PAGEIN_LOOKUP_Definition###>
						case "LKP_IN_ALTERNATE_VENDOR_PAGE":
							return new LookupFormInfo(
								"IDS_LBL_IN_ALTERNATE_VENDOR",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_ALTERNATE_VENDOR_PAGE</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorStock</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>31</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_VENDORSTOCK</ResourceID></COLUMNINFO><COLUMNINFO><strField>curUnitCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>24</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_UNLANDEDLASTCOST</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteLastPurchaseDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_LAST_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_ALTERNATE_VENDOR_PAGEIN_LOOKUP_Definition###>
												//<###LKP_IN_ALTERNATE_VENDOR1IN_LOOKUP_Definition###>
						case "LKP_IN_ALTERNATE_VENDOR1":
							return new LookupFormInfo(
								"IDS_INALTERNATEVENDOR",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_ALTERNATE_VENDOR1</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LKP_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_ALTERNATE_VENDOR1IN_LOOKUP_Definition###>
												//<###LKP_IN_BATCHCODEIN_LOOKUP_Definition###>
						case "LKP_IN_BATCHCODE":
							return new LookupFormInfo(
								"IDS_IN_BATCHLOOKUP",
								null,
								si.UserRight.IN.Adjustments.BatchControl.SetupBatch,
								si.UserRight.IN.Adjustments.BatchControl.SetupBatch,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_BATCHCODE</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_IDENTITY</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_BATCHCODEIN_LOOKUP_Definition###>
												//<###LKP_IN_BOMDETAILIN_LOOKUP_Definition###>
						case "LKP_IN_BOMDETAIL":
							return new LookupFormInfo(
								"IDS_INBOM_DETAIL_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_BOMDETAIL</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LKP_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strComponentStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COMPONENT_STOCK_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strComponentDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COMPONENT_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>curCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>intDetailNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_BOMDETAILIN_LOOKUP_Definition###>
												//<###LKP_IN_BOMLOOKUPIN_LOOKUP_Definition###>
						case "LKP_IN_BOMLOOKUP":
							return new LookupFormInfo(
								"IDS_LKPBOMCAPTION",
								null,
								si.UserRight.IN.SetupKits.SetupKits,
								si.UserRight.IN.SetupKits.SetupKits,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_BOMLOOKUP</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LKP_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>curTotEstCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_ESTIMATED</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_BOMLOOKUPIN_LOOKUP_Definition###>
												//<###LKP_IN_COST_QTYIN_LOOKUP_Definition###>
						case "LKP_IN_COST_QTY":
							return new LookupFormInfo(
								null,
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_COST_QTY</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSerialNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_SERIALNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>decQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_QUANTITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>curCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LASTCOST</ResourceID></COLUMNINFO><COLUMNINFO><strField>curTotalCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXTENDED_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bolSummary</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>2</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intDetailNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_COST_QTYIN_LOOKUP_Definition###>
												//<###LKP_IN_COST_QTY_LOTSIN_LOOKUP_Definition###>
						case "LKP_IN_COST_QTY_LOTS":
							return new LookupFormInfo(
								null,
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_COST_QTY_LOTS</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strLotNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOT_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>decQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_QUANTITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>curCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ITEM_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>curTotalCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXTENDED_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_RCVD_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteLotExpiration</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_EXPIRATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bolSummary</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intDetailNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_COST_QTY_LOTSIN_LOOKUP_Definition###>
												//<###LKP_IN_FREQUENCYCODESIN_LOOKUP_Definition###>
						case "LKP_IN_FREQUENCYCODES":
							return new LookupFormInfo(
								"IDS_FREQCODE_LKP_CAPTION",
								null,
								si.UserRight.IN.Options.FrequencyCodes,
								si.UserRight.IN.Options.FrequencyCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_FREQUENCYCODES</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCYCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_FREQUENCYCODESIN_LOOKUP_Definition###>
												//<###LKP_IN_INCODEIN_LOOKUP_Definition###>
						case "LKP_IN_INCODE":
							return new LookupFormInfo(
								"IDS_IN_INVENTORY_CODE_LOOKUP",
								null,
								si.UserRight.IN.Options.InventoryCodes,
								si.UserRight.IN.Options.InventoryCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_INCODE</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strINCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_INCODEIN_LOOKUP_Definition###>
												//<###LKP_IN_LOCATIONIN_LOOKUP_Definition###>
						case "LKP_IN_LOCATION":
							return new LookupFormInfo(
								"IDS_LOCATION_CODE_LOOKUP",
								null,
								si.UserRight.IN.Options.LocationCodes,
								si.UserRight.IN.Options.LocationCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_LOCATION</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_LOCATIONIN_LOOKUP_Definition###>
												//<###LKP_IN_LOTNUMBERSIN_LOOKUP_Definition###>
						case "LKP_IN_LOTNUMBERS":
							return new LookupFormInfo(
								"IDS_IN_LOT_NUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_LOTNUMBERS</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strLotNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>60</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOT_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>decQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_QUANTITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteLotExpiration</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXPIRATIONDATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_LOTNUMBERSIN_LOOKUP_Definition###>
												//<###LKP_IN_LOTNUMBERS_DISTINCTIN_LOOKUP_Definition###>
						case "LKP_IN_LOTNUMBERS_DISTINCT":
							return new LookupFormInfo(
								"IDS_IN_LOT_NUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_LOTNUMBERS_DISTINCT</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strLotNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>60</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOT_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>decQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_QUANTITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteLotExpiration</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXPIRATIONDATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_LOTNUMBERS_DISTINCTIN_LOOKUP_Definition###>
												//<###LKP_IN_MASTERHISTORYIN_LOOKUP_Definition###>
						case "LKP_IN_MASTERHISTORY":
							return new LookupFormInfo(
								"IDS_GL_TRANSACTION_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_MASTERHISTORY</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSourceDocument</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>14</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SOURCE_DOC</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>decLKP_Quantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_QUANTITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>curLKP_UnitCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>16</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_UNIT_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>curLKP_TotalCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>17</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TOTAL_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>curSellingPrice</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>16</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_UNIT_PRICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSourceModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>8</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MOD</ResourceID></COLUMNINFO><COLUMNINFO><strField>intPostingNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>intBOMDetail</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTransactionCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_MASTERHISTORYIN_LOOKUP_Definition###>
												//<###LKP_IN_MASTERHISTORY_1000014IN_LOOKUP_Definition###>
						case "LKP_IN_MASTERHISTORY_1000014":
							return new LookupFormInfo(
								"IDS_GL_TRANSACTION_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_MASTERHISTORY_1000014</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomerVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>14</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CSD_CUST_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>decLKP_Quantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_QUANTITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>curLKP_UnitCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>16</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_UNIT_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>curLKP_TotalCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>17</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TOTAL_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>curSellingPrice</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>16</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_UNIT_PRICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSourceModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>8</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MOD</ResourceID></COLUMNINFO><COLUMNINFO><strField>intPostingNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>intBOMDetail</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTransactionCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_MASTERHISTORY_1000014IN_LOOKUP_Definition###>
												//<###LKP_IN_MASTERHISTORY_LOTSIN_LOOKUP_Definition###>
						case "LKP_IN_MASTERHISTORY_LOTS":
							return new LookupFormInfo(
								"IDS_GL_TRANSACTION_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_MASTERHISTORY_LOTS</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSourceDocument</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>14</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SOURCE_DOC</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>decLKP_Quantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_QUANTITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLotNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOT_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>curLKP_UnitCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>16</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_UNIT_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>curLKP_TotalCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>17</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TOTAL_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>curSellingPrice</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>16</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_UNIT_PRICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSourceModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>8</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MOD</ResourceID></COLUMNINFO><COLUMNINFO><strField>intPostingNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intBOMDetail</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strTransactionCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_MASTERHISTORY_LOTSIN_LOOKUP_Definition###>
												//<###LKP_IN_MASTERLOCATIONIN_LOOKUP_Definition###>
						case "LKP_IN_MASTERLOCATION":
							return new LookupFormInfo(
								"IDS_IN_MASTER_LOCATION_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_MASTERLOCATION</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_MASTERLOCATIONIN_LOOKUP_Definition###>
												//<###LKP_IN_MULTIPACK_PROMOIN_LOOKUP_Definition###>
						case "LKP_IN_MULTIPACK_PROMO":
							return new LookupFormInfo(
								"IDS_MULITPACKCODE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_MULTIPACK_PROMO</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strMultiPackCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>100</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MULITPACKCODE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_MULTIPACK_PROMOIN_LOOKUP_Definition###>
												//<###LKP_IN_MULTIPACK2IN_LOOKUP_Definition###>
						case "LKP_IN_MULTIPACK2":
							return new LookupFormInfo(
								"IDS_MULITPACKCODE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_MULTIPACK2</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMultiPackCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>100</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MULITPACKCODE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_MULTIPACK2IN_LOOKUP_Definition###>
												//<###LKP_IN_MULTIPACKCODE1IN_LOOKUP_Definition###>
						case "LKP_IN_MULTIPACKCODE1":
							return new LookupFormInfo(
								"IDS_MULITPACKCODE",
								null,
								si.UserRight.IN.Options.MultiPackCodes,
								si.UserRight.IN.Options.MultiPackCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_MULTIPACKCODE1</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strMultiPackCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MULITPACKCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMultiPackDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_MULTIPACKCODE1IN_LOOKUP_Definition###>
												//<###LKP_IN_MULTIPACKCODE2IN_LOOKUP_Definition###>
						case "LKP_IN_MULTIPACKCODE2":
							return new LookupFormInfo(
								"IDS_MULITPACKCODE",
								null,
								si.UserRight.IN.Options.MultiPackCodes,
								si.UserRight.IN.Options.MultiPackCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_MULTIPACKCODE2</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strMultiPackCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MULITPACKCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMultiPackDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_MULTIPACKCODE2IN_LOOKUP_Definition###>
												//<###LKP_IN_PROMO_HEADERIN_LOOKUP_Definition###>
						case "LKP_IN_PROMO_HEADER":
							return new LookupFormInfo(
								"IDS_PROMOTIONAL_CODE_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_PROMO_HEADER</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strPromoCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXCLUDECODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_PROMO_HEADERIN_LOOKUP_Definition###>
												//<###LKP_IN_SAEMULTIPACKIN_LOOKUP_Definition###>
						case "LKP_IN_SAEMULTIPACK":
							return new LookupFormInfo(
								"IDS_MULITPACKCODE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_SAEMULTIPACK</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strMultiPackCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>100</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MULITPACKCODE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_SAEMULTIPACKIN_LOOKUP_Definition###>
												//<###LKP_IN_SERIAL_NUMBERSIN_LOOKUP_Definition###>
						case "LKP_IN_SERIAL_NUMBERS":
							return new LookupFormInfo(
								"IDS_SERIAL_NUMBERS",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_SERIAL_NUMBERS</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BATCH</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSerialNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_SERIALNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>4</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_SERIAL_NUMBERSIN_LOOKUP_Definition###>
												//<###LKP_IN_SHOW_LOCONLYIN_LOOKUP_Definition###>
						case "LKP_IN_SHOW_LOCONLY":
							return new LookupFormInfo(
								"IDS_IN_MASTER_LOCATION_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_SHOW_LOCONLY</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>100</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>decQuantityOnHand</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStorageSize</strField><intMaxFieldWidth>30</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>curLastCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_SHOW_LOCONLYIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCK_ALIASIN_LOOKUP_Definition###>
						case "LKP_IN_STOCK_ALIAS":
							return new LookupFormInfo(
								"IDS_IN_STOCK_ALIAS",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCK_ALIAS</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strAlias</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ALIAS</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>60</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>bolVariantSKUUPC</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCK_ALIASIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCK_AND_LOCIN_LOOKUP_Definition###>
						case "LKP_IN_STOCK_AND_LOC":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCK_AND_LOC</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>decAvailableQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_AVAILABLE_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStorageSize</strField><intMaxFieldWidth>30</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCK_AND_LOCIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCK_DESCRIN_LOOKUP_Definition###>
						case "LKP_IN_STOCK_DESCR":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCK_DESCR</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>60</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LKP_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCK_DESCRIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCK_DESCR_MLIIN_LOOKUP_Definition###>
						case "LKP_IN_STOCK_DESCR_MLI":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCK_DESCR_MLI</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LKP_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCK_DESCR_MLIIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCK_PRODUCT_TYPEIN_LOOKUP_Definition###>
						case "LKP_IN_STOCK_PRODUCT_TYPE":
							return new LookupFormInfo(
								"IDS_GLMASTER_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCK_PRODUCT_TYPE</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strProductType</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_PRODUCTTYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CTRL_STOCK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>60</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCK_PRODUCT_TYPEIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCKNUMBERIN_LOOKUP_Definition###>
						case "LKP_IN_STOCKNUMBER":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCKNUMBER</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>28</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>36</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>decAvailableQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>19</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_AVAILABLE_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStorageSize</strField><intMaxFieldWidth>30</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>17</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strGLControlAcct</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>curLastCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>bolSerializedFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bolLotInventoryFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bolUseVariants</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCKNUMBERIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCKNUMBER_AP_LOCIN_LOOKUP_Definition###>
						case "LKP_IN_STOCKNUMBER_AP_LOC":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCKNUMBER_AP_LOC</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>decAvailableQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_AVAILABLE_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStorageSize</strField><intMaxFieldWidth>30</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCKNUMBER_AP_LOCIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCKNUMBER_MLIIN_LOOKUP_Definition###>
						case "LKP_IN_STOCKNUMBER_MLI":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCKNUMBER_MLI</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>29</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>decAvailableQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_AVAILABLE_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStorageSize</strField><intMaxFieldWidth>30</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strGLControlAcct</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>curLastCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>bolSerializedFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>bolLotInventoryFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCKNUMBER_MLIIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCKNUMBER_MLI_NONSERIALIN_LOOKUP_Definition###>
						case "LKP_IN_STOCKNUMBER_MLI_NONSERIAL":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCKNUMBER_MLI_NONSERIAL</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>29</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>decAvailableQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_AVAILABLE_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStorageSize</strField><intMaxFieldWidth>30</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strGLControlAcct</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>curLastCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>bolSerializedFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCKNUMBER_MLI_NONSERIALIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCKNUMBER_MLI_PURCHIN_LOOKUP_Definition###>
						case "LKP_IN_STOCKNUMBER_MLI_PURCH":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCKNUMBER_MLI_PURCH</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>29</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_decAvailableBuyQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_AVAILABLE_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPurchaseSize</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCKNUMBER_MLI_PURCHIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCKNUMBER_MLI_PURCH_POEIN_LOOKUP_Definition###>
						case "LKP_IN_STOCKNUMBER_MLI_PURCH_POE":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								si.UserRight.PO.EnterPOs.EnterEditPOs,
								si.UserRight.PO.EnterPOs.EnterEditPOs,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCKNUMBER_MLI_PURCH_POE</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>29</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_decAvailableBuyQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_AVAILABLE_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPurchaseSize</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCKNUMBER_MLI_PURCH_POEIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCKNUMBER_MLI_UNITIN_LOOKUP_Definition###>
						case "LKP_IN_STOCKNUMBER_MLI_UNIT":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCKNUMBER_MLI_UNIT</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>29</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_decAvailableSellQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_AVAILABLE_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strUnitPackage</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCKNUMBER_MLI_UNITIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCKNUMBER_NONSERIALIN_LOOKUP_Definition###>
						case "LKP_IN_STOCKNUMBER_NONSERIAL":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCKNUMBER_NONSERIAL</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>28</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>36</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>decAvailableQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>19</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_AVAILABLE_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStorageSize</strField><intMaxFieldWidth>30</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>17</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strGLControlAcct</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>curLastCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>bolSerializedFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCKNUMBER_NONSERIALIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCKNUMBER_PURCHIN_LOOKUP_Definition###>
						case "LKP_IN_STOCKNUMBER_PURCH":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCKNUMBER_PURCH</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>28</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>36</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_decAvailableBuyQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>19</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_AVAILABLE_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPurchaseSize</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>17</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCKNUMBER_PURCHIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCKNUMBER_PURCH_POEIN_LOOKUP_Definition###>
						case "LKP_IN_STOCKNUMBER_PURCH_POE":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								si.UserRight.PO.EnterPOs.EnterEditPOs,
								si.UserRight.PO.EnterPOs.EnterEditPOs,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCKNUMBER_PURCH_POE</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>28</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>36</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_decAvailableBuyQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>19</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_AVAILABLE_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPurchaseSize</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>17</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCKNUMBER_PURCH_POEIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCKNUMBER_UNITIN_LOOKUP_Definition###>
						case "LKP_IN_STOCKNUMBER_UNIT":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								si.UserRight.IN.Stock.StockMaster.ViewStock,
								si.UserRight.IN.Stock.StockMaster.AddEditStock,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCKNUMBER_UNIT</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>28</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>36</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_decAvailableSellQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>19</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_AVAILABLE_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strUnitPackage</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>17</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCKNUMBER_UNITIN_LOOKUP_Definition###>
												//<###LKP_IN_STOCKVARIANTIN_LOOKUP_Definition###>
						case "LKP_IN_STOCKVARIANT":
							return new LookupFormInfo(
								"IDS_STOCK_VARIANT_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_STOCKVARIANT</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strVariantCode</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>100</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VARIANT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_STOCKVARIANTIN_LOOKUP_Definition###>
												//<###LKP_IN_TEMP_ALTERNATE_VENDOR_PAGEIN_LOOKUP_Definition###>
						case "LKP_IN_TEMP_ALTERNATE_VENDOR_PAGE":
							return new LookupFormInfo(
								"IDS_LBL_IN_ALTERNATE_VENDOR",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_TEMP_ALTERNATE_VENDOR_PAGE</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strGUID</strField><intMaxFieldWidth>36</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>33</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorStock</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>32</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_VENDORSTOCK</ResourceID></COLUMNINFO><COLUMNINFO><strField>curUnitCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LASTCOST</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteLastPurchaseDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_LAST_DATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_TEMP_ALTERNATE_VENDOR_PAGEIN_LOOKUP_Definition###>
												//<###LKP_IN_TEMP_ALTERNATE_VENDOR1IN_LOOKUP_Definition###>
						case "LKP_IN_TEMP_ALTERNATE_VENDOR1":
							return new LookupFormInfo(
								"IDS_INALTERNATEVENDOR",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_TEMP_ALTERNATE_VENDOR1</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strGUID</strField><intMaxFieldWidth>36</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LKP_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_IN_TEMP_ALTERNATE_VENDOR1IN_LOOKUP_Definition###>
												//<###LKP_IN_TRANS_DOCUMENTIN_LOOKUP_Definition###>
						case "LKP_IN_TRANS_DOCUMENT":
							return new LookupFormInfo(
								"IDS_GL_TRANSACTION_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_TRANS_DOCUMENT</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strSourceDocument</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_DOCUMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>4</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LKP_STOCKNO</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_TRANS_DOCUMENTIN_LOOKUP_Definition###>
												//<###LKP_IN_TRANS_STOCKNUMBERIN_LOOKUP_Definition###>
						case "LKP_IN_TRANS_STOCKNUMBER":
							return new LookupFormInfo(
								"IDS_GL_TRANSACTION_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_TRANS_STOCKNUMBER</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>4</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSourceDocument</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_DOCUMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LKP_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_TRANS_STOCKNUMBERIN_LOOKUP_Definition###>
												//<###LKP_IN_TRANS_STOCKNUMBER2IN_LOOKUP_Definition###>
						case "LKP_IN_TRANS_STOCKNUMBER2":
							return new LookupFormInfo(
								"IDS_GL_TRANSACTION_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_TRANS_STOCKNUMBER2</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LKP_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>4</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSourceDocument</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_DOCUMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_TRANS_STOCKNUMBER2IN_LOOKUP_Definition###>
												//<###LKP_IN_TRANSCODEIN_LOOKUP_Definition###>
						case "LKP_IN_TRANSCODE":
							return new LookupFormInfo(
								"IDS_IN_TRANSACTION_CODE_LOOKUP",
								null,
								si.UserRight.IN.Options.TransactionCodes,
								si.UserRight.IN.Options.TransactionCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_TRANSCODE</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strTransactionCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>60</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_TRANSCODEIN_LOOKUP_Definition###>
												//<###LKP_IN_TRANSNUMBERIN_LOOKUP_Definition###>
						case "LKP_IN_TRANSNUMBER":
							return new LookupFormInfo(
								"IDS_GL_TRANSACTION_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_TRANSNUMBER</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>4</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSourceDocument</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_DOCUMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LKP_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_TRANSNUMBERIN_LOOKUP_Definition###>
												//<###LKP_IN_UDF1IN_LOOKUP_Definition###>
						case "LKP_IN_UDF1":
							return new LookupFormInfo(
								"IDS_LBL_LKP_UDF1",
								null,
								si.UserRight.IN.Options.UserDefinedField1,
								si.UserRight.IN.Options.UserDefinedField1,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_UDF1</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strUDFCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_UDF1</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytUDFType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_UDF1IN_LOOKUP_Definition###>
												//<###LKP_IN_UDF2IN_LOOKUP_Definition###>
						case "LKP_IN_UDF2":
							return new LookupFormInfo(
								"IDS_LBL_LKP_UDF2",
								null,
								si.UserRight.IN.Options.UserDefinedField2,
								si.UserRight.IN.Options.UserDefinedField2,
								"<ROOT><GENERALINFO><strLookup>LKP_IN_UDF2</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strUDFCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_UDF2</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytUDFType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_IN_UDF2IN_LOOKUP_Definition###>
												//<###LKP_LOCATION_APIN_LOOKUP_Definition###>
						case "LKP_LOCATION_AP":
							return new LookupFormInfo(
								"IDS_LOCATION_CODE_LOOKUP",
								null,
								si.UserRight.IN.Options.LocationCodes,
								si.UserRight.IN.Options.LocationCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_LOCATION_AP</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>65</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_LOCATION_APIN_LOOKUP_Definition###>
												//<###LKP_LOCATION_STOCKIN_LOOKUP_Definition###>
						case "LKP_LOCATION_STOCK":
							return new LookupFormInfo(
								"IDS_ADJUST_STOCK_QUANTITIES",
								null,
								si.UserRight.IN.Options.LocationCodes,
								si.UserRight.IN.Options.LocationCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_LOCATION_STOCK</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_LOCATION_STOCKIN_LOOKUP_Definition###>
												//<###LKP_MASTER_BOMHEADERIN_LOOKUP_Definition###>
						case "LKP_MASTER_BOMHEADER":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_MASTER_BOMHEADER</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STOCK_ITEM_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_MASTER_BOMHEADERIN_LOOKUP_Definition###>
												//<###LKP_MASTER_NONMLILOCIN_LOOKUP_Definition###>
						case "LKP_MASTER_NONMLILOC":
							return new LookupFormInfo(
								"IDS_MASTER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_MASTER_NONMLILOC</strLookup><strModule>IN</strModule></GENERALINFO><COLUMNINFO><strField>strNonMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_LKP_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_VENDOR</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_MASTER_NONMLILOCIN_LOOKUP_Definition###>
						//</###IN_LOOKUPDICT_Definition###>


                //<###AP_LOOKUPDICT_Definition###>
						//<###LKP_AP_ALLOCATION_CODESAP_LOOKUP_Definition###>
						case "LKP_AP_ALLOCATION_CODES":
							return new LookupFormInfo(
								"IDS_GL_ALLOCATIONLOOKUP",
								null,
								si.UserRight.AP.Options.APAllocationCodes,
								si.UserRight.AP.Options.APAllocationCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_ALLOCATION_CODES</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strAllocationCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_ALLOCATION_CODESAP_LOOKUP_Definition###>
												//<###LKP_AP_BATCHCODEAP_LOOKUP_Definition###>
						case "LKP_AP_BATCHCODE":
							return new LookupFormInfo(
								"IDS_AR_BATCH_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_BATCHCODE</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BATCHNUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_IDENTITY</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_BATCHCODEAP_LOOKUP_Definition###>
												//<###LKP_AP_BATCHESAP_LOOKUP_Definition###>
						case "LKP_AP_BATCHES":
							return new LookupFormInfo(
								"IDS_AR_BATCH_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_BATCHES</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytBatchType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_IDENTITY</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_BATCHESAP_LOOKUP_Definition###>
												//<###LKP_AP_CHECK_FILTEREDAP_LOOKUP_Definition###>
						case "LKP_AP_CHECK_FILTERED":
							return new LookupFormInfo(
								"IDS_AP_OPEN_ITEM_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_CHECK_FILTERED</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REFERENCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRAN_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_curPaymentAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CHECK_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_DISCAMT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT_REM</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_CHECK_FILTEREDAP_LOOKUP_Definition###>
												//<###LKP_AP_CHECK_PAIDOUTAP_LOOKUP_Definition###>
						case "LKP_AP_CHECK_PAIDOUT":
							return new LookupFormInfo(
								"IDS_PAIDOUT_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_CHECK_PAIDOUT</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REFERENCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRAN_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CHECK_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_DISCAMT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT_REM</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSourceModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intSourceTrans</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intSourcePosting</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBRBankCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strGLCashAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_CHECK_PAIDOUTAP_LOOKUP_Definition###>
												//<###LKP_AP_CHECK_VENDORAP_LOOKUP_Definition###>
						case "LKP_AP_CHECK_VENDOR":
							return new LookupFormInfo(
								"IDS_AP_OPEN_ITEM_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_CHECK_VENDOR</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REFERENCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRAN_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CHECK_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_DISCAMT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT_REM</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_CHECK_VENDORAP_LOOKUP_Definition###>
												//<###LKP_AP_CODEAP_LOOKUP_Definition###>
						case "LKP_AP_CODE":
							return new LookupFormInfo(
								"IDS_EXCLUDECODE",
								null,
								si.UserRight.AP.Options.APCodes,
								si.UserRight.AP.Options.APCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_CODE</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strAPCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>60</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_CODEAP_LOOKUP_Definition###>
												//<###LKP_AP_CREDIT_CARD_VENDORSAP_LOOKUP_Definition###>
						case "LKP_AP_CREDIT_CARD_VENDORS":
							return new LookupFormInfo(
								"IDS_AP_LOOKUP_CC_VENDOR",
								null,
								si.UserRight.AP.Vendor.VendorMaster.ViewVendor,
								si.UserRight.AP.Vendor.VendorMaster.AddEditVendor,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_CREDIT_CARD_VENDORS</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_VENDORNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_TOTALDUE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_CREDIT_CARD_VENDORSAP_LOOKUP_Definition###>
												//<###LKP_AP_FREQUENCYCODESAP_LOOKUP_Definition###>
						case "LKP_AP_FREQUENCYCODES":
							return new LookupFormInfo(
								"IDS_FREQCODE_LKP_CAPTION",
								null,
								si.UserRight.AP.Options.APFrequencyCodes,
								si.UserRight.AP.Options.APFrequencyCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_FREQUENCYCODES</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCYCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_FREQUENCYCODESAP_LOOKUP_Definition###>
												//<###LKP_AP_HISTORYAP_LOOKUP_Definition###>
						case "LKP_AP_HISTORY":
							return new LookupFormInfo(
								"IDS_AP_HISTORY",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_HISTORY</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_REFERENCE_HASH</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>14</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_TRAN_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteDueDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>14</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_DUE_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_ORIG_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DISCOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_HISTORYAP_LOOKUP_Definition###>
												//<###LKP_AP_HISTORY_DETAILAP_LOOKUP_Definition###>
						case "LKP_AP_HISTORY_DETAIL":
							return new LookupFormInfo(
								"IDS_EMPTY",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_HISTORY_DETAIL</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>intDetailNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>3</intFormatType><intWidth>5</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LINE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strOpenPostingReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>dteOpenInvoiceTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytLineType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_DESC_STOCK_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strGLExpenseAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>5</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_EXPENSE_ACCOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteExpenseDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_EXP_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>decQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ORIGINAL_AMT</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytOpenTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_HISTORY_DETAILAP_LOOKUP_Definition###>
												//<###LKP_AP_HISTORY_DETAIL_PYMTSAP_LOOKUP_Definition###>
						case "LKP_AP_HISTORY_DETAIL_PYMTS":
							return new LookupFormInfo(
								"IDS_EMPTY",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_HISTORY_DETAIL_PYMTS</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>intDetailNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>3</intFormatType><intWidth>5</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LINE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strOpenPostingReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>dteOpenInvoiceTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>LKP_OpenTranLineType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_DESC_STOCK_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strGLExpenseAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>5</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_EXPENSE_ACCOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteExpenseDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_EXP_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>decQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>4</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ORIGINAL_AMT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>4</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DISCOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>4</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMT_REMAINING2</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_HISTORY_DETAIL_PYMTSAP_LOOKUP_Definition###>
												//<###LKP_AP_INVOICE_HEADERAP_LOOKUP_Definition###>
						case "LKP_AP_INVOICE_HEADER":
							return new LookupFormInfo(
								"IDS_AP_BILLS_LKP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_INVOICE_HEADER</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_BILL_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_VENDORNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_BILL_DATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_INVOICE_HEADERAP_LOOKUP_Definition###>
												//<###LKP_AP_MASTER_OPEN_ITEMAP_LOOKUP_Definition###>
						case "LKP_AP_MASTER_OPEN_ITEM":
							return new LookupFormInfo(
								"IDS_AP_HISTORY",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_MASTER_OPEN_ITEM</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_REFERENCE_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_TRAN_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteDueDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_DUE_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>4</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_ORIG_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DISCOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_REM_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTableUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_MASTER_OPEN_ITEMAP_LOOKUP_Definition###>
												//<###LKP_AP_OPEN_DETAILAP_LOOKUP_Definition###>
						case "LKP_AP_OPEN_DETAIL":
							return new LookupFormInfo(
								null,
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_OPEN_DETAIL</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>intDetailNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>5</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LINE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_DESC_STOCK_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strGLExpenseAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>5</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_EXPENSE_ACCOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteExpenseDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_EXP_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>decQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ORIGINAL_AMT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DISCOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMT_REMAINING2</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_OPEN_DETAILAP_LOOKUP_Definition###>
												//<###LKP_AP_OPEN_ITEMAP_LOOKUP_Definition###>
						case "LKP_AP_OPEN_ITEM":
							return new LookupFormInfo(
								"IDS_AP_OPEN_ITEM_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_OPEN_ITEM</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REFERENCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRAN_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ORIG_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DISC_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT_REM</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBRBankCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BRBANK_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>curAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strGLCashAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTableUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_OPEN_ITEMAP_LOOKUP_Definition###>
												//<###LKP_AP_OPEN_ITEM_BRAP_LOOKUP_Definition###>
						case "LKP_AP_OPEN_ITEM_BR":
							return new LookupFormInfo(
								"IDS_AP_OPEN_ITEM_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_OPEN_ITEM_BR</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REFERENCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRAN_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ORIG_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DISC_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT_REM</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBRBankCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strAccountDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>curAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strGLCashAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTableUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_OPEN_ITEM_BRAP_LOOKUP_Definition###>
												//<###LKP_AP_OPEN_ITEM_FILTEREDAP_LOOKUP_Definition###>
						case "LKP_AP_OPEN_ITEM_FILTERED":
							return new LookupFormInfo(
								"IDS_AP_OPEN_ITEM_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_OPEN_ITEM_FILTERED</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REFERENCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRAN_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ORIG_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DISC_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT_REM</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strGLCashAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBRBankCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strPONumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>dteDiscountDueDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>curUnappliedDedRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strApplyToReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytApplyToType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>curDRAmountAppliedToPay</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strFundNumber</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bolCheckCommentFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTableUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_OPEN_ITEM_FILTEREDAP_LOOKUP_Definition###>
												//<###LKP_AP_OPEN_ITEM_FILTERED_BRAP_LOOKUP_Definition###>
						case "LKP_AP_OPEN_ITEM_FILTERED_BR":
							return new LookupFormInfo(
								"IDS_AP_OPEN_ITEM_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_OPEN_ITEM_FILTERED_BR</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REFERENCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANSDATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRAN_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ORIG_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DISC_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT_REM</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strGLCashAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBRBankCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strAccountDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTableUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_OPEN_ITEM_FILTERED_BRAP_LOOKUP_Definition###>
												//<###LKP_AP_OPEN_ITEM_PAYBILLSAP_LOOKUP_Definition###>
						case "LKP_AP_OPEN_ITEM_PAYBILLS":
							return new LookupFormInfo(
								"IDS_AP_OPEN_ITEM_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_OPEN_ITEM_PAYBILLS</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REFERENCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRAN_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ORIG_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DISC_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT_REM</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBRBankCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>curAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strGLCashAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTableUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_OPEN_ITEM_PAYBILLSAP_LOOKUP_Definition###>
												//<###LKP_AP_OPEN_ITEM_PAYBILLS_BRAP_LOOKUP_Definition###>
						case "LKP_AP_OPEN_ITEM_PAYBILLS_BR":
							return new LookupFormInfo(
								"IDS_AP_OPEN_ITEM_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_OPEN_ITEM_PAYBILLS_BR</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REFERENCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRAN_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOriginalAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ORIG_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDiscountAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DISC_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountRemaining</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT_REM</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBRBankCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strAccountDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>curAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strGLCashAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTableUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_OPEN_ITEM_PAYBILLS_BRAP_LOOKUP_Definition###>
												//<###LKP_AP_RECURRING_BILLSAP_LOOKUP_Definition###>
						case "LKP_AP_RECURRING_BILLS":
							return new LookupFormInfo(
								"IDS_AP_RECURRINGBILLS",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_RECURRING_BILLS</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strInvoiceNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_INVOICE_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPONumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCYCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_RECURRING_BILLSAP_LOOKUP_Definition###>
												//<###LKP_AP_RECURRING_BILLS_FREQUENCY_CODEAP_LOOKUP_Definition###>
						case "LKP_AP_RECURRING_BILLS_FREQUENCY_CODE":
							return new LookupFormInfo(
								"IDS_AP_RECURRINGBILLS",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_RECURRING_BILLS_FREQUENCY_CODE</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_VENDORNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_INVOICE_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPONumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_RECURRING_BILLS_FREQUENCY_CODEAP_LOOKUP_Definition###>
												//<###LKP_AP_RECURRING_BILLS_VENDORAP_LOOKUP_Definition###>
						case "LKP_AP_RECURRING_BILLS_VENDOR":
							return new LookupFormInfo(
								"IDS_AP_RECURRINGBILLS",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_RECURRING_BILLS_VENDOR</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_VENDORNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_INVOICE_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPONumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_RECURRING_BILLS_VENDORAP_LOOKUP_Definition###>
												//<###LKP_AP_TRANSHEADERAP_LOOKUP_Definition###>
						case "LKP_AP_TRANSHEADER":
							return new LookupFormInfo(
								"IDS_AP_PAYMENT_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_TRANSHEADER</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytBatchType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REFERENCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_VENDORNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRAN_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBRBankCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_TRANSHEADERAP_LOOKUP_Definition###>
												//<###LKP_AP_TRANSHEADER_BRAP_LOOKUP_Definition###>
						case "LKP_AP_TRANSHEADER_BR":
							return new LookupFormInfo(
								"IDS_GL_TRANSACTION_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_TRANSHEADER_BR</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytBatchType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRAN</ResourceID></COLUMNINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REFERENCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRAN_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strAccountDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBRBankCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_TRANSHEADER_BRAP_LOOKUP_Definition###>
												//<###LKP_AP_UDF1AP_LOOKUP_Definition###>
						case "LKP_AP_UDF1":
							return new LookupFormInfo(
								"IDS_LBL_LKP_UDF1",
								null,
								si.UserRight.AP.Options.UserDefinedField1,
								si.UserRight.AP.Options.UserDefinedField1,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_UDF1</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strUDFCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_UDF1</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytUDFType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_UDF1AP_LOOKUP_Definition###>
												//<###LKP_AP_UDF2AP_LOOKUP_Definition###>
						case "LKP_AP_UDF2":
							return new LookupFormInfo(
								"IDS_LBL_LKP_UDF2",
								null,
								si.UserRight.AP.Options.UserDefinedField2,
								si.UserRight.AP.Options.UserDefinedField2,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_UDF2</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strUDFCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_UDF2</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytUDFType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_UDF2AP_LOOKUP_Definition###>
												//<###LKP_AP_VENDORAP_LOOKUP_Definition###>
						case "LKP_AP_VENDOR":
							return new LookupFormInfo(
								"IDS_VENDOR_LOOKUP",
								null,
								si.UserRight.AP.Vendor.VendorMaster.ViewVendor,
								si.UserRight.AP.Vendor.VendorMaster.AddEditVendor,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_VENDOR</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_VENDORNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAddress1</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_ADDRESS</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCity</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strProvince</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>5</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPhone</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHONE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_TOTALDUE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAPCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytDueDateControl</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytDiscountType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intDueDateDays</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>decDiscountPercent</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>byt1099Type</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bol1099ApplicableFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_VENDORAP_LOOKUP_Definition###>
												//<###LKP_AP_VENDOR_ADDRESSESAP_LOOKUP_Definition###>
						case "LKP_AP_VENDOR_ADDRESSES":
							return new LookupFormInfo(
								"IDS_AP_VENDOR_ADDRESS_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_VENDOR_ADDRESSES</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAddress1</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_ADDRESS1</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAddress2</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_ADDRESS2</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCity</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strProvince</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_PROVINCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPostalCode</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_POSTAL_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCountry</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COUNTRY</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_VENDOR_ADDRESSESAP_LOOKUP_Definition###>
												//<###LKP_AP_VENDOR_AP_ONLYAP_LOOKUP_Definition###>
						case "LKP_AP_VENDOR_AP_ONLY":
							return new LookupFormInfo(
								"IDS_VENDOR_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_VENDOR_AP_ONLY</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_VENDORNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAddress1</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_ADDRESS</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCity</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strProvince</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_VENDOR_AP_ONLYAP_LOOKUP_Definition###>
												//<###LKP_AP_VENDOR_BRAP_LOOKUP_Definition###>
						case "LKP_AP_VENDOR_BR":
							return new LookupFormInfo(
								"IDS_VENDOR_LOOKUP",
								null,
								si.UserRight.AP.Vendor.VendorMaster.ViewVendor,
								si.UserRight.AP.Vendor.VendorMaster.AddEditVendor,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_VENDOR_BR</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>23</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>32</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_VENDORNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAddress1</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_ADDRESS</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCity</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strProvince</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strAPCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strGLControlAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strGLCashAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBankAccountCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strAccountDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_AP_VENDOR_BRAP_LOOKUP_Definition###>
												//<###LKP_AP_VENDOR_NAMEAP_LOOKUP_Definition###>
						case "LKP_AP_VENDOR_NAME":
							return new LookupFormInfo(
								"IDS_VENDOR_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_VENDOR_NAME</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_VENDORNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_VENDOR_NAMEAP_LOOKUP_Definition###>
												//<###LKP_AP_VENDOR_NUMBERAP_LOOKUP_Definition###>
						case "LKP_AP_VENDOR_NUMBER":
							return new LookupFormInfo(
								"IDS_VENDOR_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_VENDOR_NUMBER</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_VENDORNAME</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_VENDOR_NUMBERAP_LOOKUP_Definition###>
												//<###LKP_AP_VENDOR_POAP_LOOKUP_Definition###>
						case "LKP_AP_VENDOR_PO":
							return new LookupFormInfo(
								"IDS_AP_VENDOR_LOOKUP",
								null,
								si.UserRight.AP.Vendor.VendorMaster.ViewVendor,
								si.UserRight.AP.Vendor.VendorMaster.AddEditVendor,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_VENDOR_PO</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAddress1</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ADDRESS</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCity</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strProvince</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>5</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPhone</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHONE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_TOTALDUE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_VENDOR_POAP_LOOKUP_Definition###>
												//<###LKP_AP_VENDOR_PO_ENTRYAP_LOOKUP_Definition###>
						case "LKP_AP_VENDOR_PO_ENTRY":
							return new LookupFormInfo(
								"IDS_AP_VENDOR_LOOKUP",
								null,
								si.UserRight.PO.EnterPOs.EnterEditPOs,
								si.UserRight.PO.EnterPOs.EnterEditPOs,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_VENDOR_PO_ENTRY</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAddress1</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ADDRESS</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCity</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strProvince</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>5</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPhone</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHONE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_TOTALDUE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_VENDOR_PO_ENTRYAP_LOOKUP_Definition###>
												//<###LKP_AP_VENDOR_UNIQUEAP_LOOKUP_Definition###>
						case "LKP_AP_VENDOR_UNIQUE":
							return new LookupFormInfo(
								"IDS_VENDOR_LOOKUP",
								null,
								si.UserRight.AP.Vendor.VendorMaster.ViewVendor,
								si.UserRight.AP.Vendor.VendorMaster.AddEditVendor,
								"<ROOT><GENERALINFO><strLookup>LKP_AP_VENDOR_UNIQUE</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>23</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>32</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_VENDORNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAddress1</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_ADDRESS</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCity</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strProvince</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_AP_VENDOR_UNIQUEAP_LOOKUP_Definition###>
												//<###LKP_MONTH_BAL_HISTAP_LOOKUP_Definition###>
						case "LKP_MONTH_BAL_HIST":
							return new LookupFormInfo(
								"IDS_AP_MONTHLY_BAL_HIST_REPORT",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_MONTH_BAL_HIST</strLookup><strModule>AP</strModule></GENERALINFO><COLUMNINFO><strField>dteDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curCreditBalance</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_CREDIT_BALANCE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curDebitBalance</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>75</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_DEBIT_BALANCE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_MONTH_BAL_HISTAP_LOOKUP_Definition###>
						//</###AP_LOOKUPDICT_Definition###>


                //<###BR_LOOKUPDICT_Definition###>
						//<###LKP_BR_BANK_ACCT_CODEBR_LOOKUP_Definition###>
						case "LKP_BR_BANK_ACCT_CODE":
							return new LookupFormInfo(
								"IDS_BR_BANK_ACCT_CODE",
								null,
								si.UserRight.BR.BankAccount.AccountMaintenance,
								si.UserRight.BR.BankAccount.AccountMaintenance,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_BANK_ACCT_CODE</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>strBankAccountCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BANKACCOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAccountDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ACCOUNT_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_BR_BANK_ACCT_CODEBR_LOOKUP_Definition###>
												//<###LKP_BR_BANKREGISTERBR_LOOKUP_Definition###>
						case "LKP_BR_BANKREGISTER":
							return new LookupFormInfo(
								null,
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_BANKREGISTER</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>strCheckDocumentNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ITEMNUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTransactionDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTransactionType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>14</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_strPayeeDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytCheckStatus</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STATUS</ResourceID></COLUMNINFO><COLUMNINFO><strField>strSourceModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>6</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_GL_SRC</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_BR_BANKREGISTERBR_LOOKUP_Definition###>
												//<###LKP_BR_BATCHBR_LOOKUP_Definition###>
						case "LKP_BR_BATCH":
							return new LookupFormInfo(
								"IDS_AR_BATCH_LOOKUP",
								null,
								si.UserRight.BR.EnterActivity.BatchControl.SetupBatch,
								si.UserRight.BR.EnterActivity.BatchControl.SetupBatch,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_BATCH</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>14</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BATCHNUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_IDENTITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytBatchType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_BR_BATCHBR_LOOKUP_Definition###>
												//<###LKP_BR_CATEGORYCODESBR_LOOKUP_Definition###>
						case "LKP_BR_CATEGORYCODES":
							return new LookupFormInfo(
								"IDS_BR_CATEGORYCODELOOKUP",
								null,
								si.UserRight.BR.Options.CategoryCode,
								si.UserRight.BR.Options.CategoryCode,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_CATEGORYCODES</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>strCategoryCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CATEGORY_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_BR_CATEGORYCODESBR_LOOKUP_Definition###>
												//<###LKP_BR_CHECKTRANSACTIONBR_LOOKUP_Definition###>
						case "LKP_BR_CHECKTRANSACTION":
							return new LookupFormInfo(
								"IDS_CHECK_TRANS_LOOKUP",
								null,
								si.UserRight.BR.EnterActivity.EnterBankActivity,
								si.UserRight.BR.EnterActivity.EnterBankActivity,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_CHECKTRANSACTION</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_strPayeeDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_PAYEE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCheckDocumentNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CHECK_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytBatchType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_BR_CHECKTRANSACTIONBR_LOOKUP_Definition###>
												//<###LKP_BR_FREQUENCYCODESBR_LOOKUP_Definition###>
						case "LKP_BR_FREQUENCYCODES":
							return new LookupFormInfo(
								"IDS_FREQCODE_LKP_CAPTION",
								null,
								si.UserRight.BR.Options.FrequencyCode,
								si.UserRight.BR.Options.FrequencyCode,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_FREQUENCYCODES</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCYCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_BR_FREQUENCYCODESBR_LOOKUP_Definition###>
												//<###LKP_BR_ITEMNUMBERBR_LOOKUP_Definition###>
						case "LKP_BR_ITEMNUMBER":
							return new LookupFormInfo(
								"IDS_ITEM_NUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_ITEMNUMBER</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>strCheckDocumentNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_ITEM_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTransactionType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_strPayeeDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PAYEEDESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTransactionDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_ITEMDATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytCheckStatus</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STATUS</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBankAccountCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_BR_ITEMNUMBERBR_LOOKUP_Definition###>
												//<###LKP_BR_PAYEECARDFILEBR_LOOKUP_Definition###>
						case "LKP_BR_PAYEECARDFILE":
							return new LookupFormInfo(
								"IDS_BR_PAYEE_LOOKUP",
								null,
								si.UserRight.BR.Options.PayeeCardFile,
								si.UserRight.BR.Options.PayeeCardFile,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_PAYEECARDFILE</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>strCompanyIndividualName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_COMPIND_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPayeeName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_PAYEE_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPayeePhone</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHONE_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_CreationModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_PAYEE_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPayeeCode</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLastName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strFirstName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strMiddleInitial</strField><intMaxFieldWidth>1</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_BR_PAYEECARDFILEBR_LOOKUP_Definition###>
												//<###LKP_BR_PAYEECARDFILE_COMPANYBR_LOOKUP_Definition###>
						case "LKP_BR_PAYEECARDFILE_COMPANY":
							return new LookupFormInfo(
								"IDS_BR_PAYEE_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_PAYEECARDFILE_COMPANY</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>strCompanyIndividualName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXCLUDECOMPANYNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPayeeName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_PAYEE_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPayeePhone</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHONE_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_CreationModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_PAYEE_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPayeeCode</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_BR_PAYEECARDFILE_COMPANYBR_LOOKUP_Definition###>
												//<###LKP_BR_PAYEECARDFILE_INDIVIDUALBR_LOOKUP_Definition###>
						case "LKP_BR_PAYEECARDFILE_INDIVIDUAL":
							return new LookupFormInfo(
								"IDS_BR_PAYEE_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_PAYEECARDFILE_INDIVIDUAL</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>strCompanyIndividualName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_INDIVIDUAL_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPayeeName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_PAYEE_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPayeePhone</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHONE_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_CreationModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_PAYEE_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPayeeCode</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLastName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strFirstName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strMiddleInitial</strField><intMaxFieldWidth>1</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_BR_PAYEECARDFILE_INDIVIDUALBR_LOOKUP_Definition###>
												//<###LKP_BR_RECONCILIATION_ITEMBR_LOOKUP_Definition###>
						case "LKP_BR_RECONCILIATION_ITEM":
							return new LookupFormInfo(
								"IDS_RECONCILIATION_ITEM_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_RECONCILIATION_ITEM</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>strDocumentNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_ITEM_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteDateProcessed</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPayeeDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>49</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_PAYEE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytBatchType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_BR_RECONCILIATION_ITEMBR_LOOKUP_Definition###>
												//<###LKP_BR_RECONCILLIATIONBR_LOOKUP_Definition###>
						case "LKP_BR_RECONCILLIATION":
							return new LookupFormInfo(
								"IDS_RECONCILLIATION_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_RECONCILLIATION</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>strCheckDocumentNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CHECKDOCUMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTransactionDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTransactionType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_strPayeeDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>64</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_PAYEE_NAME_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBankAccountCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytCheckStatus</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_BR_RECONCILLIATIONBR_LOOKUP_Definition###>
												//<###LKP_BR_RECURRING_ACTIVITYBR_LOOKUP_Definition###>
						case "LKP_BR_RECURRING_ACTIVITY":
							return new LookupFormInfo(
								"IDS_BR_RECURRING_ACTIVITY_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_RECURRING_ACTIVITY</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>strCheckDocumentNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CHECKDOCUMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTransactionType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_strPayeeDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PAYEEDESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_BR_RECURRING_ACTIVITYBR_LOOKUP_Definition###>
												//<###LKP_BR_RECURRING_CHECKDOCBR_LOOKUP_Definition###>
						case "LKP_BR_RECURRING_CHECKDOC":
							return new LookupFormInfo(
								"IDS_RECURRING_CHECKDOC_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_RECURRING_CHECKDOC</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCheckDocumentNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CHECKDOCUMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_strPayeeDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>24</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_PAYEE_NAME_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTransactionType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>14</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteCreationDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_ITEMDATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>29</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_BR_RECURRING_CHECKDOCBR_LOOKUP_Definition###>
												//<###LKP_BR_TRANSACTIONBR_LOOKUP_Definition###>
						case "LKP_BR_TRANSACTION":
							return new LookupFormInfo(
								"IDS_GL_TRANSACTION_LOOKUP",
								null,
								si.UserRight.BR.EnterActivity.EnterBankActivity,
								si.UserRight.BR.EnterActivity.EnterBankActivity,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_TRANSACTION</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCheckDocumentNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_ITEM_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_strPayeeDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>24</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_PAYEE_NAME_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTransactionType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>14</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ITEM_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTransactionDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_ITEMDATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>29</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytBatchType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_BR_TRANSACTIONBR_LOOKUP_Definition###>
												//<###LKP_BR_VOIDED_CHECKDOCBR_LOOKUP_Definition###>
						case "LKP_BR_VOIDED_CHECKDOC":
							return new LookupFormInfo(
								"IDS_VOIDED_CHECKDOCUMENT_LOOKUP",
								null,
								si.UserRight.BR.EnterActivity.VoidBankActivity,
								si.UserRight.BR.EnterActivity.VoidBankActivity,
								"<ROOT><GENERALINFO><strLookup>LKP_BR_VOIDED_CHECKDOC</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCheckDocumentNumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_ITEM_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_strPayeeDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>33</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_PAYEE_NAME_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTransactionDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>11</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BR_ITEMDATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmount</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytVoidedOriginalItemLineType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ITEM_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytBatchType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_BR_VOIDED_CHECKDOCBR_LOOKUP_Definition###>
												//<###LKP_BRCODE_FOR_APBR_LOOKUP_Definition###>
						case "LKP_BRCODE_FOR_AP":
							return new LookupFormInfo(
								null,
								null,
								si.UserRight.BR.BankAccount.AccountMaintenance,
								si.UserRight.BR.BankAccount.AccountMaintenance,
								"<ROOT><GENERALINFO><strLookup>LKP_BRCODE_FOR_AP</strLookup><strModule>BR</strModule></GENERALINFO><COLUMNINFO><strField>strBankAccountCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAccountDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_BRCODE_FOR_APBR_LOOKUP_Definition###>
						//</###BR_LOOKUPDICT_Definition###>


                //<###CT_LOOKUPDICT_Definition###>
						//<###LKP_CT_REPORTSCT_LOOKUP_Definition###>
						case "LKP_CT_REPORTS":
							return new LookupFormInfo(
								null,
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_CT_REPORTS</strLookup><strModule>CT</strModule></GENERALINFO><COLUMNINFO><strField>dteTimestamp</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TIME</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytReportType</strField><intMaxFieldWidth>3</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REPORTTYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCompanyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COMPCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCompanyName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXCLUDECOMPANYNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>txtReportXML</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TEXT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_CT_REPORTSCT_LOOKUP_Definition###>
												//<###LKP_CURRENCYCT_LOOKUP_Definition###>
						case "LKP_CURRENCY":
							return new LookupFormInfo(
								"IDS_CAPTION_CURRENCIES",
								null,
								si.UserRight.CT.Options.Currencies,
								si.UserRight.CT.Options.Currencies,
								"<ROOT><GENERALINFO><strLookup>LKP_CURRENCY</strLookup><strModule>CT</strModule></GENERALINFO><COLUMNINFO><strField>strCurrencyCode</strField><intMaxFieldWidth>3</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_CURRENCY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCurrencyCodeDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_CURRENCYCT_LOOKUP_Definition###>
												//<###LKP_EXCHANGERATECT_LOOKUP_Definition###>
						case "LKP_EXCHANGERATE":
							return new LookupFormInfo(
								"IDS_CAPTION_CURRENCIES",
								null,
								si.UserRight.CT.Options.Currencies,
								si.UserRight.CT.Options.Currencies,
								"<ROOT><GENERALINFO><strLookup>LKP_EXCHANGERATE</strLookup><strModule>CT</strModule></GENERALINFO><COLUMNINFO><strField>strCurrencyCode</strField><intMaxFieldWidth>3</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_CURRENCY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCurrencyCodeDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>decConversionRate</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXCHANGE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_EXCHANGERATECT_LOOKUP_Definition###>
												//<###LKP_FREQUENCYCODESCT_LOOKUP_Definition###>
						case "LKP_FREQUENCYCODES":
							return new LookupFormInfo(
								"IDS_FREQUENCYCODES",
								null,
								si.UserRight.CT.Options.FrequencyCodes,
								si.UserRight.CT.Options.FrequencyCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_FREQUENCYCODES</strLookup><strModule>CT</strModule></GENERALINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCYCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_FREQUENCYCODESCT_LOOKUP_Definition###>
												//<###LKP_UDF_TYPESCT_LOOKUP_Definition###>
						case "LKP_UDF_TYPES":
							return new LookupFormInfo(
								"IDS_USER_DEFINED_FIELDS_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_UDF_TYPES</strLookup><strModule>CT</strModule></GENERALINFO><COLUMNINFO><strField>UDF_ID</strField><intMaxFieldWidth>32</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strCaption</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>55</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_UDF_TITLE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytFieldType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PROMO_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bolLookup</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>8</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOOKUP_TITLE</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_Length</strField><intMaxFieldWidth>5</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>16</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SIZE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strFormat</strField><intMaxFieldWidth>128</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bolShared</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytLength</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_UDF_TYPESCT_LOOKUP_Definition###>
						//</###CT_LOOKUPDICT_Definition###>


                //<###JC_LOOKUPDICT_Definition###>
						//<###LKP_JC_BATCHESJC_LOOKUP_Definition###>
						case "LKP_JC_BATCHES":
							return new LookupFormInfo(
								"IDS_AR_BATCH_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_JC_BATCHES</strLookup><strModule>JC</strModule></GENERALINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BATCH</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_IDENTITY</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_JC_BATCHESJC_LOOKUP_Definition###>
												//<###LKP_JC_COSTCODESJC_LOOKUP_Definition###>
						case "LKP_JC_COSTCODES":
							return new LookupFormInfo(
								"IDS_COST_CODES_LOOKUP",
								null,
								si.UserRight.PR.Options.Codes.StatusCodes,
								si.UserRight.PR.Options.Codes.StatusCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_JC_COSTCODES</strLookup><strModule>JC</strModule></GENERALINFO><COLUMNINFO><strField>strCostCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCostType</strField><intMaxFieldWidth>1</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>60</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_JC_COSTCODESJC_LOOKUP_Definition###>
												//<###LKP_JC_FREQUENCYCODESJC_LOOKUP_Definition###>
						case "LKP_JC_FREQUENCYCODES":
							return new LookupFormInfo(
								"IDS_FREQCODE_LKP_CAPTION",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_JC_FREQUENCYCODES</strLookup><strModule>JC</strModule></GENERALINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCYCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_JC_FREQUENCYCODESJC_LOOKUP_Definition###>
												//<###LKP_JC_JOB_WIP_NBRJC_LOOKUP_Definition###>
						case "LKP_JC_JOB_WIP_NBR":
							return new LookupFormInfo(
								"IDS_DETAIL_NUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_JC_JOB_WIP_NBR</strLookup><strModule>JC</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strJobCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_JOB</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPhaseCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHASE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCostCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCostType</strField><intMaxFieldWidth>1</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intDetailNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>3</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_REFERENCE_HASH</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTransactionDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_TRAN_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>decQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_QUANTITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>curActualCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_JC_JOB_WIP_NBRJC_LOOKUP_Definition###>
												//<###LKP_JC_JOBSJC_LOOKUP_Definition###>
						case "LKP_JC_JOBS":
							return new LookupFormInfo(
								"IDS_JOBS_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_JC_JOBS</strLookup><strModule>JC</strModule></GENERALINFO><COLUMNINFO><strField>strJobCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_JOB</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_CUSTOMER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStockNumber</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STOCK_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>curCostEstimate</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ESTIMATED_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>curActualCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>curRemainingWIP</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REMAINING_WIP</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_JC_JOBSJC_LOOKUP_Definition###>
												//<###LKP_JC_PHASESJC_LOOKUP_Definition###>
						case "LKP_JC_PHASES":
							return new LookupFormInfo(
								"IDS_PHASES_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_JC_PHASES</strLookup><strModule>JC</strModule></GENERALINFO><COLUMNINFO><strField>strPhaseCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHASE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_JC_PHASESJC_LOOKUP_Definition###>
												//<###LKP_JC_TRAN_NBRJC_LOOKUP_Definition###>
						case "LKP_JC_TRAN_NBR":
							return new LookupFormInfo(
								"IDS_TRANSACTION_NBR_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_JC_TRAN_NBR</strLookup><strModule>JC</strModule></GENERALINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytBatchType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytReversalType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>3</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strJobCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_JOB</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPhaseCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHASE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCostCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCostType</strField><intMaxFieldWidth>1</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>curActualCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_JC_TRAN_NBRJC_LOOKUP_Definition###>
												//<###LKP_JC_TRANSFER_NBRJC_LOOKUP_Definition###>
						case "LKP_JC_TRANSFER_NBR":
							return new LookupFormInfo(
								"IDS_TRANSACTION_NBR_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_JC_TRANSFER_NBR</strLookup><strModule>JC</strModule></GENERALINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>3</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BATCH</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTransactionDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_TRAN_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strJobCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_JOB</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStockNumber</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STOCK_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>decQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_QUANTITY</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_JC_TRANSFER_NBRJC_LOOKUP_Definition###>
												//<###LKP_JC_WIP_NBRJC_LOOKUP_Definition###>
						case "LKP_JC_WIP_NBR":
							return new LookupFormInfo(
								"IDS_DETAIL_NUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_JC_WIP_NBR</strLookup><strModule>JC</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strJobCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_JOB</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPhaseCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHASE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCostCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCostType</strField><intMaxFieldWidth>1</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intDetailNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>3</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DETAIL_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strReference</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_REFERENCE_HASH</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTransactionDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_TRAN_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>decQuantity</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_QUANTITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>curActualCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_JC_WIP_NBRJC_LOOKUP_Definition###>
												//<###LKP_JOB_COSTCODEJC_LOOKUP_Definition###>
						case "LKP_JOB_COSTCODE":
							return new LookupFormInfo(
								"IDS_MATERIAL_COSTCODE_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_JOB_COSTCODE</strLookup><strModule>JC</strModule></GENERALINFO><COLUMNINFO><strField>strCostCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>55</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>curEstimatedCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ESTIMATED_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>intRowID</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>3</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strJobCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strPhaseCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_JOB_COSTCODEJC_LOOKUP_Definition###>
												//<###LKP_JOB_COSTCODE_ALLJOBSJC_LOOKUP_Definition###>
						case "LKP_JOB_COSTCODE_ALLJOBS":
							return new LookupFormInfo(
								"IDS_MATERIAL_COSTCODE_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_JOB_COSTCODE_ALLJOBS</strLookup><strModule>JC</strModule></GENERALINFO><COLUMNINFO><strField>strJobCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_JOB</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPhaseCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHASE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCostCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>31</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>curEstimatedCost</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ESTIMATED_COST</ResourceID></COLUMNINFO><COLUMNINFO><strField>intRowID</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>3</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_JOB_COSTCODE_ALLJOBSJC_LOOKUP_Definition###>
												//<###LKP_JOB_COSTCODE_TRANSFERJC_LOOKUP_Definition###>
						case "LKP_JOB_COSTCODE_TRANSFER":
							return new LookupFormInfo(
								"IDS_MATERIAL_COSTCODE_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_JOB_COSTCODE_TRANSFER</strLookup><strModule>JC</strModule></GENERALINFO><COLUMNINFO><strField>strJobCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_JOB</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPhaseCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHASE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCostCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COST_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_JOB_COSTCODE_TRANSFERJC_LOOKUP_Definition###>
												//<###LKP_JOB_PHASEJC_LOOKUP_Definition###>
						case "LKP_JOB_PHASE":
							return new LookupFormInfo(
								"IDS_PHASES_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_JOB_PHASE</strLookup><strModule>JC</strModule></GENERALINFO><COLUMNINFO><strField>strCostCode</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHASE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_JOB_PHASEJC_LOOKUP_Definition###>
						//</###JC_LOOKUPDICT_Definition###>


                //<###PR_LOOKUPDICT_Definition###>
						//<###LKP_PR_BATCHESPR_LOOKUP_Definition###>
						case "LKP_PR_BATCHES":
							return new LookupFormInfo(
								"IDS_AR_BATCH_LOOKUP",
								null,
								si.UserRight.PR.EnterPayroll.BatchControl.SetupBatch,
								si.UserRight.PR.EnterPayroll.BatchControl.SetupBatch,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_BATCHES</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BATCHNUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_IDENTITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_PR_BATCHESPR_LOOKUP_Definition###>
												//<###LKP_PR_BEN_DED_CODESPR_LOOKUP_Definition###>
						case "LKP_PR_BEN_DED_CODES":
							return new LookupFormInfo(
								"IDS_PR_BENEFIT_DEDUCTION_CODES_LOOKUP",
								null,
								si.UserRight.PR.Options.Codes.BenDedCodes,
								si.UserRight.PR.Options.Codes.BenDedCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_BEN_DED_CODES</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCodeClass</strField><intMaxFieldWidth>1</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CLASS</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>60</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bolDefaultActive1PayPeriod</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bolDefaultActive2PayPeriod</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bolDefaultActive3PayPeriod</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bolDefaultActive4PayPeriod</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bolDefaultActive5PayPeriod</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_PR_BEN_DED_CODESPR_LOOKUP_Definition###>
												//<###LKP_PR_DEPARTMENTCODESPR_LOOKUP_Definition###>
						case "LKP_PR_DEPARTMENTCODES":
							return new LookupFormInfo(
								"IDS_DEPT_CODE_LOOKUP",
								null,
								si.UserRight.PR.Options.Codes.DeptCodes,
								si.UserRight.PR.Options.Codes.DeptCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_DEPARTMENTCODES</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strDepartmentCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strWagesRegularAccount</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>5</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REGULAR_WAGE_EXPENSE_ACCOUNT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_DEPARTMENTCODESPR_LOOKUP_Definition###>
												//<###LKP_PR_EMP_BEN_DED_CODESPR_LOOKUP_Definition###>
						case "LKP_PR_EMP_BEN_DED_CODES":
							return new LookupFormInfo(
								"IDS_PR_BENEFIT_DEDUCTION_CODES_LOOKUP",
								null,
								si.UserRight.PR.Employee.EmployeeMaintenance.Total,
								si.UserRight.PR.Employee.EmployeeMaintenance.Total,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_EMP_BEN_DED_CODES</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCodeClass</strField><intMaxFieldWidth>1</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CLASS</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_EMP_BEN_DED_CODESPR_LOOKUP_Definition###>
												//<###LKP_PR_EMPLOYEEPR_LOOKUP_Definition###>
						case "LKP_PR_EMPLOYEE":
							return new LookupFormInfo(
								"IDS_EMPLOYEE_LKP_CAPTION",
								null,
								si.UserRight.PR.Employee.EmployeeMaintenance.Total,
								si.UserRight.PR.Employee.EmployeeMaintenance.Total,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_EMPLOYEE</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strEmployee</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_FormattedName</strField><intMaxFieldWidth>110</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDepartmentCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DEPARTMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytPayType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PAYMENT_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStatusCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATUS</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_EMPLOYEEPR_LOOKUP_Definition###>
												//<###LKP_PR_EMPLOYEE_DAILYUNITSPR_LOOKUP_Definition###>
						case "LKP_PR_EMPLOYEE_DAILYUNITS":
							return new LookupFormInfo(
								"IDS_EMPLOYEE_LKP_CAPTION",
								null,
								si.UserRight.PR.Employee.EmployeeMaintenance.Total,
								si.UserRight.PR.Employee.EmployeeMaintenance.Total,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_EMPLOYEE_DAILYUNITS</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strEmployee</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_FormattedName</strField><intMaxFieldWidth>110</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDepartmentCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DEPARTMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytPayType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PAYMENT_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStatusCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATUS</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_EMPLOYEE_DAILYUNITSPR_LOOKUP_Definition###>
												//<###LKP_PR_EMPLOYEE_NAMEPR_LOOKUP_Definition###>
						case "LKP_PR_EMPLOYEE_NAME":
							return new LookupFormInfo(
								"IDS_EMPLOYEE_LKP_CAPTION",
								null,
								si.UserRight.PR.Employee.EmployeeMaintenance.Total,
								si.UserRight.PR.Employee.EmployeeMaintenance.Total,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_EMPLOYEE_NAME</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>LKP_FormattedName</strField><intMaxFieldWidth>110</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strEmployee</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDepartmentCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DEPARTMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytPayType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PAYMENT_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStatusCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATUS</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_EMPLOYEE_NAMEPR_LOOKUP_Definition###>
												//<###LKP_PR_EMPLOYEE_NAME_DAILYUNITSPR_LOOKUP_Definition###>
						case "LKP_PR_EMPLOYEE_NAME_DAILYUNITS":
							return new LookupFormInfo(
								"IDS_EMPLOYEE_LKP_CAPTION",
								null,
								si.UserRight.PR.Employee.EmployeeMaintenance.Total,
								si.UserRight.PR.Employee.EmployeeMaintenance.Total,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_EMPLOYEE_NAME_DAILYUNITS</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strEmployee</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_FormattedName</strField><intMaxFieldWidth>110</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDepartmentCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DEPARTMENT</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytPayType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PAYMENT_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStatusCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATUS</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_EMPLOYEE_NAME_DAILYUNITSPR_LOOKUP_Definition###>
												//<###LKP_PR_EMPLOYEETAXCODESPR_LOOKUP_Definition###>
						case "LKP_PR_EMPLOYEETAXCODES":
							return new LookupFormInfo(
								"IDS_TAX_CODE_LKP_CAPTION",
								null,
								si.UserRight.PR.Employee.EmployeeMaintenance.Total,
								si.UserRight.PR.Employee.EmployeeMaintenance.Total,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_EMPLOYEETAXCODES</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strTaxCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PR_TAX_CODE_LKP_CAPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTaxType</strField><intMaxFieldWidth>1</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PR_TAX_TYPE_LKP_CAPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>60</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PR_DESCRIPTION_LKP_CAPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_EMPLOYEETAXCODESPR_LOOKUP_Definition###>
												//<###LKP_PR_FREQUENCYCODESPR_LOOKUP_Definition###>
						case "LKP_PR_FREQUENCYCODES":
							return new LookupFormInfo(
								"IDS_FREQCODE_LKP_CAPTION",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_FREQUENCYCODES</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCYCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_PR_FREQUENCYCODESPR_LOOKUP_Definition###>
												//<###LKP_PR_LEAVECODESPR_LOOKUP_Definition###>
						case "LKP_PR_LEAVECODES":
							return new LookupFormInfo(
								"IDS_LEAVECODE_LKP_CAPTION",
								null,
								si.UserRight.PR.Options.Codes.LeaveCodes,
								si.UserRight.PR.Options.Codes.LeaveCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_LEAVECODES</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strLeaveCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>55</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLeaveType</strField><intMaxFieldWidth>1</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>decApplyRate</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ACCRUAL_RATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curCutoff</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ACCUMULATION_LIMIT</ResourceID></COLUMNINFO><COLUMNINFO><strField>decAccrueAtEvery</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bolRollOverUnused</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bolApplyRemainingToAccrued</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_PR_LEAVECODESPR_LOOKUP_Definition###>
												//<###LKP_PR_OPENITEMPR_LOOKUP_Definition###>
						case "LKP_PR_OPENITEM":
							return new LookupFormInfo(
								"IDS_CHECK_NUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_OPENITEM</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strCheckNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CHECK_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strEmployee</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_FormattedName</strField><intMaxFieldWidth>110</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTransaction</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE_OF_CHECK</ResourceID></COLUMNINFO><COLUMNINFO><strField>curNetPay</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CHECK_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_PR_OPENITEMPR_LOOKUP_Definition###>
												//<###LKP_PR_OVERTIME_CODESPR_LOOKUP_Definition###>
						case "LKP_PR_OVERTIME_CODES":
							return new LookupFormInfo(
								"IDS_OVERTIME_CODES",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_OVERTIME_CODES</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strOvertimeCode</strField><intMaxFieldWidth>24</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_OVERTIME_CODESPR_LOOKUP_Definition###>
												//<###LKP_PR_PAYRATEPR_LOOKUP_Definition###>
						case "LKP_PR_PAYRATE":
							return new LookupFormInfo(
								"IDS_PAY_RATE_CODE_LOOKUP",
								null,
								si.UserRight.PR.Employee.EmployeeMaintenance.Total,
								si.UserRight.PR.Employee.EmployeeMaintenance.Total,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_PAYRATE</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strPayRate</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PAY_RATE_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>curRegularRate</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REGULAR_RATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOtherTime1Rate</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_OTHER_UNITS_1</ResourceID></COLUMNINFO><COLUMNINFO><strField>curOtherTime2Rate</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>9</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_OTHER_UNITS_2</ResourceID></COLUMNINFO><COLUMNINFO><strField>strEmployee</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_PAYRATEPR_LOOKUP_Definition###>
												//<###LKP_PR_PROJECTCODESPR_LOOKUP_Definition###>
						case "LKP_PR_PROJECTCODES":
							return new LookupFormInfo(
								"IDS_PROJCODE_LKP_CAPTION",
								null,
								si.UserRight.PR.Reports.EmployeeProjectCodes,
								si.UserRight.PR.Reports.EmployeeProjectCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_PROJECTCODES</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strProjectCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>24</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PROJECT_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription1</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>76</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strNotes</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NOTES</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_PROJECTCODESPR_LOOKUP_Definition###>
												//<###LKP_PR_SHELTERCODESPR_LOOKUP_Definition###>
						case "LKP_PR_SHELTERCODES":
							return new LookupFormInfo(
								"IDS_SHELTER_CODE_LKP_CAPTION",
								null,
								si.UserRight.PR.Options.Codes.ShelterCodes,
								si.UserRight.PR.Options.Codes.ShelterCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_SHELTERCODES</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strShelterCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_SHELTERCODESPR_LOOKUP_Definition###>
												//<###LKP_PR_STATUS_CODESPR_LOOKUP_Definition###>
						case "LKP_PR_STATUS_CODES":
							return new LookupFormInfo(
								"IDS_STATUS_CODES_LOOKUP",
								null,
								si.UserRight.PR.Options.Codes.StatusCodes,
								si.UserRight.PR.Options.Codes.StatusCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_STATUS_CODES</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strStatusCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATUS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>60</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytStatusType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATUS_TYPE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_STATUS_CODESPR_LOOKUP_Definition###>
												//<###LKP_PR_TAXCODESPR_LOOKUP_Definition###>
						case "LKP_PR_TAXCODES":
							return new LookupFormInfo(
								"IDS_TAX_CODE_LKP_CAPTION",
								null,
								si.UserRight.PR.Options.Codes.TaxCodes,
								si.UserRight.PR.Options.Codes.TaxCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_TAXCODES</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strTaxCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PR_TAX_CODE_LKP_CAPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTaxType</strField><intMaxFieldWidth>1</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PR_TAX_TYPE_LKP_CAPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PR_DESCRIPTION_LKP_CAPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strState</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_TAXCODESPR_LOOKUP_Definition###>
												//<###LKP_PR_TAXCODES_UTILITYPR_LOOKUP_Definition###>
						case "LKP_PR_TAXCODES_UTILITY":
							return new LookupFormInfo(
								"IDS_TAX_CODE_LKP_CAPTION",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_TAXCODES_UTILITY</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strTaxCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PR_TAX_CODE_LKP_CAPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strTaxType</strField><intMaxFieldWidth>1</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PR_TAX_TYPE_LKP_CAPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PR_DESCRIPTION_LKP_CAPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_TAXCODES_UTILITYPR_LOOKUP_Definition###>
												//<###LKP_PR_TRANS_CHECKNOPR_LOOKUP_Definition###>
						case "LKP_PR_TRANS_CHECKNO":
							return new LookupFormInfo(
								"IDS_CHECK_NUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_TRANS_CHECKNO</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>strCheckNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CHECK_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strEmployee</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_FormattedName</strField><intMaxFieldWidth>110</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTransaction</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE_OF_CHECK</ResourceID></COLUMNINFO><COLUMNINFO><strField>curNetPay</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CHECK_AMOUNT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_TRANS_CHECKNOPR_LOOKUP_Definition###>
												//<###LKP_PR_TRANSACTION_NBRPR_LOOKUP_Definition###>
						case "LKP_PR_TRANSACTION_NBR":
							return new LookupFormInfo(
								"IDS_TRANSACTION_NBR_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_TRANSACTION_NBR</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strEmployee</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_FormattedName</strField><intMaxFieldWidth>110</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EMPLOYEE_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCheckNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CHECK_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>curNetPay</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CHECK_AMOUNT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_TRANSACTION_NBRPR_LOOKUP_Definition###>
												//<###LKP_PR_UDF_CODESPR_LOOKUP_Definition###>
						case "LKP_PR_UDF_CODES":
							return new LookupFormInfo(
								"IDS_IN_CODE_LOOKUP",
								null,
								si.UserRight.PR.Options.Codes.UdfCodes,
								si.UserRight.PR.Options.Codes.UdfCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_PR_UDF_CODES</strLookup><strModule>PR</strModule></GENERALINFO><COLUMNINFO><strField>UDF_ID</strField><intMaxFieldWidth>32</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PR_UDF_CODESPR_LOOKUP_Definition###>
						//</###PR_LOOKUPDICT_Definition###>


                //<###GB_LOOKUPDICT_Definition###>
						//<###LKP_ADDCHANGEGROUPSGB_LOOKUP_Definition###>
						case "LKP_ADDCHANGEGROUPS":
							return new LookupFormInfo(
								"IDS_GROUPS_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_ADDCHANGEGROUPS</strLookup><strModule>GB</strModule></GENERALINFO><COLUMNINFO><strField>strGroupID</strField><intMaxFieldWidth>15</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_GROUPID</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCompanyID</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COMPANY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strGroupDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_GROUPNAME</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_ADDCHANGEGROUPSGB_LOOKUP_Definition###>
												//<###LKP_ADDCHANGEUSERSGB_LOOKUP_Definition###>
						case "LKP_ADDCHANGEUSERS":
							return new LookupFormInfo(
								"IDS_USERS_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_ADDCHANGEUSERS</strLookup><strModule>GB</strModule></GENERALINFO><COLUMNINFO><strField>strUserID</strField><intMaxFieldWidth>15</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_USER_ID</ResourceID></COLUMNINFO><COLUMNINFO><strField>strUserName</strField><intMaxFieldWidth>100</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_USER_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCompanyID</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_ADDCHANGEUSERSGB_LOOKUP_Definition###>
												//<###LKP_COPYGROUPSCOMPANYGB_LOOKUP_Definition###>
						case "LKP_COPYGROUPSCOMPANY":
							return new LookupFormInfo(
								null,
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_COPYGROUPSCOMPANY</strLookup><strModule>GB</strModule></GENERALINFO><COLUMNINFO><strField>strCompanyID</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXCLUDECODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COMPANY</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_COPYGROUPSCOMPANYGB_LOOKUP_Definition###>
												//<###LKP_COPYRIGHTSGB_LOOKUP_Definition###>
						case "LKP_COPYRIGHTS":
							return new LookupFormInfo(
								null,
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_COPYRIGHTS</strLookup><strModule>GB</strModule></GENERALINFO><COLUMNINFO><strField>strUserID</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_USER_ID</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCompanyID</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXCLUDECODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COMPANY</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_COPYRIGHTSGB_LOOKUP_Definition###>
												//<###LKP_COPYRIGHTSFROMGROUPSGB_LOOKUP_Definition###>
						case "LKP_COPYRIGHTSFROMGROUPS":
							return new LookupFormInfo(
								null,
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_COPYRIGHTSFROMGROUPS</strLookup><strModule>GB</strModule></GENERALINFO><COLUMNINFO><strField>strGroupID</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_GROUPID</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCompanyID</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COMPANY</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_COPYRIGHTSFROMGROUPSGB_LOOKUP_Definition###>
						//</###GB_LOOKUPDICT_Definition###>


                //<###PO_LOOKUPDICT_Definition###>
						//<###LKP_PO_BATCHPO_LOOKUP_Definition###>
						case "LKP_PO_BATCH":
							return new LookupFormInfo(
								"IDS_PO_RECEIVING_LOOKUP",
								null,
								si.UserRight.PO.ReceivePOs.BatchControl.SetupBatch,
								si.UserRight.PO.ReceivePOs.BatchControl.SetupBatch,
								"<ROOT><GENERALINFO><strLookup>LKP_PO_BATCH</strLookup><strModule>PO</strModule></GENERALINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BATCHNUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_IDENTITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytBatchType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_PO_BATCHPO_LOOKUP_Definition###>
												//<###LKP_PO_BUYERPO_LOOKUP_Definition###>
						case "LKP_PO_BUYER":
							return new LookupFormInfo(
								"IDS_BUYER_LOOKUP",
								null,
								si.UserRight.PO.Options.Codes.Buyer,
								si.UserRight.PO.Options.Codes.Buyer,
								"<ROOT><GENERALINFO><strLookup>LKP_PO_BUYER</strLookup><strModule>PO</strModule></GENERALINFO><COLUMNINFO><strField>strBuyerCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PO_BUYER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBuyerName</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PO_BUYER_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PO_BUYERPO_LOOKUP_Definition###>
												//<###LKP_PO_COMMENTCODESPO_LOOKUP_Definition###>
						case "LKP_PO_COMMENTCODES":
							return new LookupFormInfo(
								"IDS_COMMENTCODESLOOKUP",
								null,
								si.UserRight.PO.Options.Codes.Comment,
								si.UserRight.PO.Options.Codes.Comment,
								"<ROOT><GENERALINFO><strLookup>LKP_PO_COMMENTCODES</strLookup><strModule>PO</strModule></GENERALINFO><COLUMNINFO><strField>strCommentCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COMMENTCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_PROMPT_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PO_COMMENTCODESPO_LOOKUP_Definition###>
												//<###LKP_PO_DEPT_CODESPO_LOOKUP_Definition###>
						case "LKP_PO_DEPT_CODES":
							return new LookupFormInfo(
								"IDS_DEPT_CODE_LOOKUP",
								null,
								si.UserRight.PO.Options.Codes.Department,
								si.UserRight.PO.Options.Codes.Department,
								"<ROOT><GENERALINFO><strLookup>LKP_PO_DEPT_CODES</strLookup><strModule>PO</strModule></GENERALINFO><COLUMNINFO><strField>strDepartmentCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DEPARTMENT_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PO_DEPT_CODESPO_LOOKUP_Definition###>
												//<###LKP_PO_FREQUENCYCODESPO_LOOKUP_Definition###>
						case "LKP_PO_FREQUENCYCODES":
							return new LookupFormInfo(
								"IDS_FREQCODE_LKP_CAPTION",
								null,
								si.UserRight.PO.Options.Codes.Frequency,
								si.UserRight.PO.Options.Codes.Frequency,
								"<ROOT><GENERALINFO><strLookup>LKP_PO_FREQUENCYCODES</strLookup><strModule>PO</strModule></GENERALINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCYCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_PO_FREQUENCYCODESPO_LOOKUP_Definition###>
												//<###LKP_PO_LAYOUTCODEPO_LOOKUP_Definition###>
						case "LKP_PO_LAYOUTCODE":
							return new LookupFormInfo(
								"IDS_PO_LAYOUTCODELOOKUP",
								null,
								si.UserRight.PO.Options.SetupScreenLayout,
								si.UserRight.PO.Options.SetupScreenLayout,
								"<ROOT><GENERALINFO><strLookup>LKP_PO_LAYOUTCODE</strLookup><strModule>PO</strModule></GENERALINFO><COLUMNINFO><strField>strScreenCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LAYOUT_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytEntryScreen</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_ENTRY_WINDOW</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>60</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PO_LAYOUTCODEPO_LOOKUP_Definition###>
												//<###LKP_PO_NUMBERPO_LOOKUP_Definition###>
						case "LKP_PO_NUMBER":
							return new LookupFormInfo(
								"IDS_PUCHASE_ORDER_LKP_TITLE",
								null,
								si.UserRight.PO.ReceivePOs.BatchControl.SetupBatch,
								si.UserRight.PO.ReceivePOs.BatchControl.SetupBatch,
								"<ROOT><GENERALINFO><strLookup>LKP_PO_NUMBER</strLookup><strModule>PO</strModule></GENERALINFO><COLUMNINFO><strField>strPONumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PO_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBuyerCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PO_BUYER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dtePODate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PO_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytBatchType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_PO_NUMBERPO_LOOKUP_Definition###>
												//<###LKP_PO_NUMBER_HISTORYPO_LOOKUP_Definition###>
						case "LKP_PO_NUMBER_HISTORY":
							return new LookupFormInfo(
								"IDS_PURCHASE_ORDER_LKP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_PO_NUMBER_HISTORY</strLookup><strModule>PO</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strPONumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PO_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strUniquePONumber</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBuyerCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PO_BUYER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dtePODate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PO_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bolPOCompleted</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_PO_NUMBER_HISTORYPO_LOOKUP_Definition###>
												//<###LKP_PREISSUED_AVAILABLEPO_LOOKUP_Definition###>
						case "LKP_PREISSUED_AVAILABLE":
							return new LookupFormInfo(
								"IDS_PREISSUED_PO_NUMBER_LOOKUP",
								null,
								si.UserRight.PO.Options.PreIssuePOs,
								si.UserRight.PO.Options.PreIssuePOs,
								"<ROOT><GENERALINFO><strLookup>LKP_PREISSUED_AVAILABLE</strLookup><strModule>PO</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strPONumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PO_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBuyer</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PO_BUYER</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PREISSUED_AVAILABLEPO_LOOKUP_Definition###>
												//<###LKP_PREISSUED_POPO_LOOKUP_Definition###>
						case "LKP_PREISSUED_PO":
							return new LookupFormInfo(
								"IDS_PREISSUED_PO_NUMBER_LOOKUP",
								null,
								si.UserRight.PO.Options.PreIssuePOs,
								si.UserRight.PO.Options.PreIssuePOs,
								"<ROOT><GENERALINFO><strLookup>LKP_PREISSUED_PO</strLookup><strModule>PO</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strPONumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PO_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBuyer</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PO_BUYER</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PREISSUED_POPO_LOOKUP_Definition###>
												//<###LKP_RECEIVING_TRANSACTIONPO_LOOKUP_Definition###>
						case "LKP_RECEIVING_TRANSACTION":
							return new LookupFormInfo(
								"IDS_RECEIVING_TRAN_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_RECEIVING_TRANSACTION</strLookup><strModule>PO</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytBatchType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_TRANSACTION_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPONumber</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PO_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_RECEIVING_TRANSACTIONPO_LOOKUP_Definition###>
												//<###LKP_RECURRING_VENDORPO_LOOKUP_Definition###>
						case "LKP_RECURRING_VENDOR":
							return new LookupFormInfo(
								"IDS_VENDOR_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_RECURRING_VENDOR</strLookup><strModule>PO</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytBatchType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strVendor</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strVendorName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_VENDOR_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strAddress1</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>19</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ADDRESS</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCity</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>9</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CITY</ResourceID></COLUMNINFO><COLUMNINFO><strField>strProvince</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>6</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_STATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPhone</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>13</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHONE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>14</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_TOTALDUE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_RECURRING_VENDORPO_LOOKUP_Definition###>
												//<###LKP_UDF_CODESPO_LOOKUP_Definition###>
						case "LKP_UDF_CODES":
							return new LookupFormInfo(
								"IDS_IN_CODE_LOOKUP",
								null,
								si.UserRight.PO.Options.Codes.UdfCodes,
								si.UserRight.PO.Options.Codes.UdfCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_UDF_CODES</strLookup><strModule>PO</strModule></GENERALINFO><COLUMNINFO><strField>UDF_ID</strField><intMaxFieldWidth>32</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_UDF_CODESPO_LOOKUP_Definition###>
						//</###PO_LOOKUPDICT_Definition###>


                //<###SA_LOOKUPDICT_Definition###>
						//<###LKP_ALTERNATE_TENDER_CODESA_LOOKUP_Definition###>
						case "LKP_ALTERNATE_TENDER_CODE":
							return new LookupFormInfo(
								"IDS_ALT_TEND_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_ALTERNATE_TENDER_CODE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strAltTenderCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SAF_ALTERNATE_TENDER_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_ALTERNATE_TENDER_CODESA_LOOKUP_Definition###>
												//<###LKP_DEPOSIT_JOURNSA_LOOKUP_Definition###>
						case "LKP_DEPOSIT_JOURN":
							return new LookupFormInfo(
								"IDS_CT_DEPOSIT_JOURNAL_REPORT",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_DEPOSIT_JOURN</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER1</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBatchRegNo</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytTranTypeFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_DEPOSIT_JOURNSA_LOOKUP_Definition###>
												//<###LKP_DEPOSIT_JOURNAL_INVOICESA_LOOKUP_Definition###>
						case "LKP_DEPOSIT_JOURNAL_INVOICE":
							return new LookupFormInfo(
								"IDS_CT_DEPOSIT_JOURNAL_REPORT",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_DEPOSIT_JOURNAL_INVOICE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER1</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBatchRegNo</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytTranTypeFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytPaymentType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_DEPOSIT_JOURNAL_INVOICESA_LOOKUP_Definition###>
												//<###LKP_EXCHANGE_RATESSA_LOOKUP_Definition###>
						case "LKP_EXCHANGE_RATES":
							return new LookupFormInfo(
								"IDS_EXCHANGE_RATES",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_EXCHANGE_RATES</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCurrencyCode</strField><intMaxFieldWidth>3</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_CURRENCYCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCurrencyCodeDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>decConversionRate</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_EXCHANGERATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytNoOfDecimals</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_DECIMALPLACES</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_EXCHANGE_RATESSA_LOOKUP_Definition###>
												//<###LKP_LAYAWAYSA_LOOKUP_Definition###>
						case "LKP_LAYAWAY":
							return new LookupFormInfo(
								"IDS_AR_SALESPERSONCODE_LAYAWAYS",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_LAYAWAY</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLayawayNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>17</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strContact</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>24</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_CONTACT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPhoneNo</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TELEPHONE</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteDateCreated</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATECREATED</ResourceID></COLUMNINFO><COLUMNINFO><strField>curTotalAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>22</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REMAINING_AMOUNT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_LAYAWAYSA_LOOKUP_Definition###>
												//<###LKP_LAYAWAY_ARSA_LOOKUP_Definition###>
						case "LKP_LAYAWAY_AR":
							return new LookupFormInfo(
								"IDS_AR_SALESPERSONCODE_LAYAWAYS",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_LAYAWAY_AR</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLayawayNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>23</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_LBL_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteDateCreated</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>18</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATECREATED</ResourceID></COLUMNINFO><COLUMNINFO><strField>curTotalAmountDue</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>23</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REMAINING_AMOUNT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_LAYAWAY_ARSA_LOOKUP_Definition###>
												//<###LKP_LAYAWAY_SALESDETAILSA_LOOKUP_Definition###>
						case "LKP_LAYAWAY_SALESDETAIL":
							return new LookupFormInfo(
								null,
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_LAYAWAY_SALESDETAIL</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>intDetailNumber</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>1</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LINE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKID</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>decQuantityShipped</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>11</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_QTY</ResourceID></COLUMNINFO><COLUMNINFO><strField>curUnitPrBefDisc</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_PRICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curExtendedPrice</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_EXTENDED</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBatchRegNo</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytLineType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_LAYAWAY_SALESDETAILSA_LOOKUP_Definition###>
												//<###LKP_LAYAWAYMASTERSA_LOOKUP_Definition###>
						case "LKP_LAYAWAYMASTER":
							return new LookupFormInfo(
								"IDS_LAYAWAY_MASTER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_LAYAWAYMASTER</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strContact</strField><intMaxFieldWidth>35</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CONTACT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_LAYAWAYMASTERSA_LOOKUP_Definition###>
												//<###LKP_NONINVENTORY_CODESA_LOOKUP_Definition###>
						case "LKP_NONINVENTORY_CODE":
							return new LookupFormInfo(
								"IDS_SA_NON_INVENTORY_LOOKUP",
								null,
								si.UserRight.SA.Options.Codes.NonInventory.Normal,
								si.UserRight.SA.Options.Codes.NonInventory.Normal,
								"<ROOT><GENERALINFO><strLookup>LKP_NONINVENTORY_CODE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strNonInventoryCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NON_INVENTORY_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytCoupon</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COUPON_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_NONINVENTORY_CODESA_LOOKUP_Definition###>
												//<###LKP_PAIDOUT_CODESSA_LOOKUP_Definition###>
						case "LKP_PAIDOUT_CODES":
							return new LookupFormInfo(
								"IDS_SAF_PAIDOUT_CODES",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_PAIDOUT_CODES</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strPaidOutCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SAF_PAIDOUT_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_PAIDOUT_CODESSA_LOOKUP_Definition###>
												//<###LKP_RECEIPT_FORMATSA_LOOKUP_Definition###>
						case "LKP_RECEIPT_FORMAT":
							return new LookupFormInfo(
								"IDS_RECEIPT_FORMAT_CODES_LOOKUP",
								null,
								si.UserRight.SA.Options.Codes.InvoiceFormat,
								si.UserRight.SA.Options.Codes.InvoiceFormat,
								"<ROOT><GENERALINFO><strLookup>LKP_RECEIPT_FORMAT</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strFormatCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_RFC_FORMAT_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_RECEIPT_FORMATSA_LOOKUP_Definition###>
												//<###LKP_RETURN_DEPOSITSA_LOOKUP_Definition###>
						case "LKP_RETURN_DEPOSIT":
							return new LookupFormInfo(
								"IDS_SALES_RETURN_DEPOSIT_LKP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_RETURN_DEPOSIT</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>dteDeposit</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>33</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytPaymentType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>33</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TENDER_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>LKP_curDepositsNotRefunded</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>33</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>intWorkOrderInvUniq</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDepositGUID</strField><intMaxFieldWidth>36</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_RETURN_DEPOSITSA_LOOKUP_Definition###>
												//<###LKP_SA_BATCHSA_LOOKUP_Definition###>
						case "LKP_SA_BATCH":
							return new LookupFormInfo(
								"IDS_GL_BATCHLOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_BATCH</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strBatchCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BATCH</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_IDENTITY</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_BATCHSA_LOOKUP_Definition###>
												//<###LKP_SA_BO_STOCKSA_LOOKUP_Definition###>
						case "LKP_SA_BO_STOCK":
							return new LookupFormInfo(
								"IDS_IN_STOCK_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_BO_STOCK</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>33</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>33</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strUnitPackage</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>34</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_BO_STOCKSA_LOOKUP_Definition###>
												//<###LKP_SA_BOCUSTOMERSA_LOOKUP_Definition###>
						case "LKP_SA_BOCUSTOMER":
							return new LookupFormInfo(
								"IDS_SA_BOCUSTOMERLOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_BOCUSTOMER</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_LBL_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_BOCUSTOMERSA_LOOKUP_Definition###>
												//<###LKP_SA_CCSA_LOOKUP_Definition###>
						case "LKP_SA_CC":
							return new LookupFormInfo(
								"IDS_SAF_CC_CODE_LOOKUP",
								null,
								si.UserRight.SA.Options.Codes.CustomTrackingCCCode,
								si.UserRight.SA.Options.Codes.CustomTrackingCCCode,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_CC</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCCCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SAF_CC_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_CCSA_LOOKUP_Definition###>
												//<###LKP_SA_COMMENTSA_LOOKUP_Definition###>
						case "LKP_SA_COMMENT":
							return new LookupFormInfo(
								"IDS_COMMENTCODESLOOKUP",
								null,
								si.UserRight.SA.Options.Codes.Comment,
								si.UserRight.SA.Options.Codes.Comment,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_COMMENT</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCommentCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_COMMENTCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strActualComment</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_COMMENTSA_LOOKUP_Definition###>
												//<###LKP_SA_CREDITCARD_CODESA_LOOKUP_Definition###>
						case "LKP_SA_CREDITCARD_CODE":
							return new LookupFormInfo(
								"IDS_CREDIT_CARD_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_CREDITCARD_CODE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCreditCardCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_CREDITCARD_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_CREDITCARD_CODESA_LOOKUP_Definition###>
												//<###LKP_SA_CURRENT_CUSTOMERSA_LOOKUP_Definition###>
						case "LKP_SA_CURRENT_CUSTOMER":
							return new LookupFormInfo(
								"IDS_SA_CUSTOMERNUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_CURRENT_CUSTOMER</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_CURRENT_CUSTOMERSA_LOOKUP_Definition###>
												//<###LKP_SA_CURRENT_CUSTOMER1SA_LOOKUP_Definition###>
						case "LKP_SA_CURRENT_CUSTOMER1":
							return new LookupFormInfo(
								"IDS_SA_CUSTOMERNUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_CURRENT_CUSTOMER1</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_LBL_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>FMTDECU_CUSTNAME</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_CURRENT_CUSTOMER1SA_LOOKUP_Definition###>
												//<###LKP_SA_CURRENT_INVOICESA_LOOKUP_Definition###>
						case "LKP_SA_CURRENT_INVOICE":
							return new LookupFormInfo(
								"IDS_SA_INVOICENUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_CURRENT_INVOICE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_TRANS_INV_DATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_CURRENT_INVOICESA_LOOKUP_Definition###>
												//<###LKP_SA_CURRENT_INVOICE1SA_LOOKUP_Definition###>
						case "LKP_SA_CURRENT_INVOICE1":
							return new LookupFormInfo(
								"IDS_SA_INVOICENUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_CURRENT_INVOICE1</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>FMTDEMI_INVOICENBR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_LBL_CUSTOMER_NUMBER</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_CURRENT_INVOICE1SA_LOOKUP_Definition###>
												//<###LKP_SA_CURRENT_INVOICE2SA_LOOKUP_Definition###>
						case "LKP_SA_CURRENT_INVOICE2":
							return new LookupFormInfo(
								"IDS_SA_INVOICENUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_CURRENT_INVOICE2</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_TRANS_INV_DATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_CURRENT_INVOICE2SA_LOOKUP_Definition###>
												//<###LKP_SA_CURRENT_STOCKSA_LOOKUP_Definition###>
						case "LKP_SA_CURRENT_STOCK":
							return new LookupFormInfo(
								"IDS_SA_CURRENT_STOCK_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_CURRENT_STOCK</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>45</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strUnitPackage</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intDetailNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_CURRENT_STOCKSA_LOOKUP_Definition###>
												//<###LKP_SA_CURRENT_STOCK_MLISA_LOOKUP_Definition###>
						case "LKP_SA_CURRENT_STOCK_MLI":
							return new LookupFormInfo(
								"IDS_SA_CURRENT_STOCK_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_CURRENT_STOCK_MLI</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strStock</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMLILocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_STOCKLOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>120</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>45</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strUnitPackage</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_MEASURE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intDetailNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_CURRENT_STOCK_MLISA_LOOKUP_Definition###>
												//<###LKP_SA_CUSTOMERSA_LOOKUP_Definition###>
						case "LKP_SA_CUSTOMER":
							return new LookupFormInfo(
								"IDS_MASTER_CUSTOMER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_CUSTOMER</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPhone</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PHONE_NUMBER</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_CUSTOMERSA_LOOKUP_Definition###>
												//<###LKP_SA_CUSTOMER_SPECIAL_PRICINGSA_LOOKUP_Definition###>
						case "LKP_SA_CUSTOMER_SPECIAL_PRICING":
							return new LookupFormInfo(
								"IDS_SA_CUSTOMER_PRICING_LKP_CAP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_CUSTOMER_SPECIAL_PRICING</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>100</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_LBL_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_CUSTOMER_SPECIAL_PRICINGSA_LOOKUP_Definition###>
												//<###LKP_SA_DEVICE_CODESA_LOOKUP_Definition###>
						case "LKP_SA_DEVICE_CODE":
							return new LookupFormInfo(
								"IDS_DEVICE_CODE_LOOKUP",
								null,
								si.UserRight.SA.Options.Codes.Devices,
								si.UserRight.SA.Options.Codes.Devices,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_DEVICE_CODE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strDeviceCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DEVICE_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytDeviceType</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_DEVICE_CODESA_LOOKUP_Definition###>
												//<###LKP_SA_DISCOUNT_CODESSA_LOOKUP_Definition###>
						case "LKP_SA_DISCOUNT_CODES":
							return new LookupFormInfo(
								"IDS_DISC_CODE_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_DISCOUNT_CODES</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strDiscountLeft</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_DISCOUNTCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDiscountRight</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_IN_DISCOUNTCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>decDiscountPercent</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_DISCOUNT_CODESSA_LOOKUP_Definition###>
												//<###LKP_SA_FLAGCHECKSA_LOOKUP_Definition###>
						case "LKP_SA_FLAGCHECK":
							return new LookupFormInfo(
								"IDS_SA_MAINTAINFLAGCHECK_HEAD",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_FLAGCHECK</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCheckAcctNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ACCOUNTNUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDrivLicNo</strField><intMaxFieldWidth>15</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>60</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DLNUMBER</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_FLAGCHECKSA_LOOKUP_Definition###>
												//<###LKP_SA_FREQUECYCODESSA_LOOKUP_Definition###>
						case "LKP_SA_FREQUECYCODES":
							return new LookupFormInfo(
								"IDS_FREQCODE_LKP_CAPTION",
								null,
								si.UserRight.SA.Options.Codes.FrequencyCodes,
								si.UserRight.SA.Options.Codes.FrequencyCodes,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_FREQUECYCODES</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCYCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strModule</strField><intMaxFieldWidth>2</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_FREQUECYCODESSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_BATCHSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_BATCH":
							return new LookupFormInfo(
								"IDS_GL_BATCHLOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_BATCH</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBatchRegNo</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BATCH</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_BATCHSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_CUSTOMERSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_CUSTOMER":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_CUSTOMER</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MODULE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_CUSTOMERSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_CUSTOMER_JCSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_CUSTOMER_JC":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_CUSTOMER_JC</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MODULE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_CUSTOMER_JCSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_CUSTOMER_OESA_LOOKUP_Definition###>
						case "LKP_SA_HIST_CUSTOMER_OE":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_CUSTOMER_OE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MODULE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_CUSTOMER_OESA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_CUSTOMER_OE_AND_JCSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_CUSTOMER_OE_AND_JC":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_CUSTOMER_OE_AND_JC</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MODULE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_CUSTOMER_OE_AND_JCSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_CUSTOMER_OE_AND_POSSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_CUSTOMER_OE_AND_POS":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_CUSTOMER_OE_AND_POS</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MODULE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_CUSTOMER_OE_AND_POSSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_CUSTOMER_POSSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_CUSTOMER_POS":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_CUSTOMER_POS</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MODULE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_CUSTOMER_POSSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_CUSTOMER_POS_AND_JCSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_CUSTOMER_POS_AND_JC":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_CUSTOMER_POS_AND_JC</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MODULE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_CUSTOMER_POS_AND_JCSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_CUSTOMER1SA_LOOKUP_Definition###>
						case "LKP_SA_HIST_CUSTOMER1":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_CUSTOMER1</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_LBL_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>FMTDEMI_INVOICENBR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>60</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>FMTDECU_CUSTNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_CUSTOMER1SA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_INVOICE_RECEIPTSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_INVOICE_RECEIPT":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_INVOICE_RECEIPT</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>16</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MODULE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_INVOICE_RECEIPTSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_INVOICE_RECEIPT_JCSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_INVOICE_RECEIPT_JC":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_INVOICE_RECEIPT_JC</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MODULE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_INVOICE_RECEIPT_JCSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_INVOICE_RECEIPT_OESA_LOOKUP_Definition###>
						case "LKP_SA_HIST_INVOICE_RECEIPT_OE":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_INVOICE_RECEIPT_OE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MODULE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_INVOICE_RECEIPT_OESA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_INVOICE_RECEIPT_OE_AND_JCSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_INVOICE_RECEIPT_OE_AND_JC":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_INVOICE_RECEIPT_OE_AND_JC</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MODULE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_INVOICE_RECEIPT_OE_AND_JCSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_INVOICE_RECEIPT_OE_AND_POSSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_INVOICE_RECEIPT_OE_AND_POS":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_INVOICE_RECEIPT_OE_AND_POS</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MODULE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_INVOICE_RECEIPT_OE_AND_POSSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_INVOICE_RECEIPT_POSSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_INVOICE_RECEIPT_POS":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_INVOICE_RECEIPT_POS</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MODULE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_INVOICE_RECEIPT_POSSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_INVOICE_RECEIPT_POS_AND_JCSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_INVOICE_RECEIPT_POS_AND_JC":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_INVOICE_RECEIPT_POS_AND_JC</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_MODULE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_INVOICE_RECEIPT_POS_AND_JCSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_INVOICESSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_INVOICES":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_INVOICES</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_INVOICESSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_INVOICES1SA_LOOKUP_Definition###>
						case "LKP_SA_HIST_INVOICES1":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_INVOICES1</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>FMTDEMI_INVOICENBR</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>75</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>FMTDECU_CUSTNAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_INVOICES1SA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_ORDERSSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_ORDERS":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_ORDERS</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_ORDERSSA_LOOKUP_Definition###>
												//<###LKP_SA_HIST_RECEIPTSSA_LOOKUP_Definition###>
						case "LKP_SA_HIST_RECEIPTS":
							return new LookupFormInfo(
								"IDS_SA_RECEIPTS_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_HIST_RECEIPTS</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_RECEIPT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_HIST_RECEIPTSSA_LOOKUP_Definition###>
												//<###LKP_SA_INVOICE_BY_CUSTOMERSA_LOOKUP_Definition###>
						case "LKP_SA_INVOICE_BY_CUSTOMER":
							return new LookupFormInfo(
								"IDS_SA_INVOICES_LOOKUP_TITLE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_INVOICE_BY_CUSTOMER</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intUnique</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_CUSTOMER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NAME</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICEDATE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curTotalPayment</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PO_INVOICE_TOTAL</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_INVOICE_BY_CUSTOMERSA_LOOKUP_Definition###>
												//<###LKP_SA_INVOICE_CURRENT_MWSA_LOOKUP_Definition###>
						case "LKP_SA_INVOICE_CURRENT_MW":
							return new LookupFormInfo(
								"IDS_SA_INVOICENUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_INVOICE_CURRENT_MW</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>45</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_TRANS_INV_DATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_INVOICE_CURRENT_MWSA_LOOKUP_Definition###>
												//<###LKP_SA_INVOICE_HISTORY_MWSA_LOOKUP_Definition###>
						case "LKP_SA_INVOICE_HISTORY_MW":
							return new LookupFormInfo(
								"IDS_SA_INVOICENUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_INVOICE_HISTORY_MW</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>45</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_TRANS_INV_DATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_INVOICE_HISTORY_MWSA_LOOKUP_Definition###>
												//<###LKP_SA_INVOICEBOSA_LOOKUP_Definition###>
						case "LKP_SA_INVOICEBO":
							return new LookupFormInfo(
								"IDS_SA_BACKORDERLOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_INVOICEBO</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_INVOICENUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_LBL_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_TRANS_INV_DATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_INVOICEBOSA_LOOKUP_Definition###>
												//<###LKP_SA_INVOICENUMBERSA_LOOKUP_Definition###>
						case "LKP_SA_INVOICENUMBER":
							return new LookupFormInfo(
								"IDS_SA_INVOICENUMBER_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_INVOICENUMBER</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_LBL_CUSTOMER_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>dteTranInvoiceDate</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>2</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DATE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_INVOICENUMBERSA_LOOKUP_Definition###>
												//<###LKP_SA_ITEMBUTTONGROUPCODESA_LOOKUP_Definition###>
						case "LKP_SA_ITEMBUTTONGROUPCODE":
							return new LookupFormInfo(
								"IDS_ITEM_GROUP_CODE_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_ITEMBUTTONGROUPCODE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strButtonGroup</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ITEM_GROUP</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SA_ITEMBUTTONGROUPCODESA_LOOKUP_Definition###>
												//<###LKP_SA_MARKUP_CODESA_LOOKUP_Definition###>
						case "LKP_SA_MARKUP_CODE":
							return new LookupFormInfo(
								"IDS_MARKUP_CODE_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_MARKUP_CODE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strMarkupLeft</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AR_DISCOUNTCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strMarkupRight</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_IN_DISCOUNTCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>40</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_MARKUP_CODESA_LOOKUP_Definition###>
												//<###LKP_SA_PREPAIDSERVCETYPESA_LOOKUP_Definition###>
						case "LKP_SA_PREPAIDSERVCETYPE":
							return new LookupFormInfo(
								"IDS_PREPAID_SERVICE_TYPE_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_PREPAIDSERVCETYPE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strPrepaidServiceType</strField><intMaxFieldWidth>30</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>100</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PREPAID_SERVICE_TYPE</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_PREPAIDSERVCETYPESA_LOOKUP_Definition###>
												//<###LKP_SA_PRICE_LEVEL_CODESSA_LOOKUP_Definition###>
						case "LKP_SA_PRICE_LEVEL_CODES":
							return new LookupFormInfo(
								"IDS_SAF_PRICE_LEVEL_CODES",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_PRICE_LEVEL_CODES</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strPriceLevelLeft</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_ARTYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPriceLevelRight</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LBL_INCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>52</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_PRICE_LEVEL_CODESSA_LOOKUP_Definition###>
												//<###LKP_SA_PRICE_LEVEL_CODES_RIGHTSA_LOOKUP_Definition###>
						case "LKP_SA_PRICE_LEVEL_CODES_RIGHT":
							return new LookupFormInfo(
								"IDS_IN_CODES",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_PRICE_LEVEL_CODES_RIGHT</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strINCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_EXCLUDECODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>80</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_PRICE_LEVEL_CODES_RIGHTSA_LOOKUP_Definition###>
												//<###LKP_SA_PRINTER_CODESSA_LOOKUP_Definition###>
						case "LKP_SA_PRINTER_CODES":
							return new LookupFormInfo(
								"IDS_PRINTER_CODE_LOOKUP",
								null,
								si.UserRight.SA.Options.Codes.Printer,
								si.UserRight.SA.Options.Codes.Printer,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_PRINTER_CODES</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>intPrinterNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PRINTER_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_PRINTER_CODESSA_LOOKUP_Definition###>
												//<###LKP_SA_REC_TRAN_CUSTOMERSA_LOOKUP_Definition###>
						case "LKP_SA_REC_TRAN_CUSTOMER":
							return new LookupFormInfo(
								"IDS_RECURRING_CUSTOMER",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_REC_TRAN_CUSTOMER</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUST_NAME2</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>curTotalPayment</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AP_PAYMENT</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_REC_TRAN_CUSTOMERSA_LOOKUP_Definition###>
												//<###LKP_SA_REC_TRAN_FREQ_CODESA_LOOKUP_Definition###>
						case "LKP_SA_REC_TRAN_FREQ_CODE":
							return new LookupFormInfo(
								"IDS_RECURRING_FREQUENCY",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_REC_TRAN_FREQ_CODE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strFrequencyCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_FREQUENCYCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>45</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUST_NAME2</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_REC_TRAN_FREQ_CODESA_LOOKUP_Definition###>
												//<###LKP_SA_REC_TRAN_INVOICESA_LOOKUP_Definition###>
						case "LKP_SA_REC_TRAN_INVOICE":
							return new LookupFormInfo(
								"IDS_RECURRING_INVOICE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_REC_TRAN_INVOICE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_INVOICE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUST_NAME2</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_REC_TRAN_INVOICESA_LOOKUP_Definition###>
												//<###LKP_SA_REGISTER_CODESSA_LOOKUP_Definition###>
						case "LKP_SA_REGISTER_CODES":
							return new LookupFormInfo(
								"IDS_REGISTER_CODE_LOOKUP",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_REGISTER_CODES</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LOCATION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strRegisterCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_REGISTERCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_REGISTER_CODESSA_LOOKUP_Definition###>
												//<###LKP_SA_SALES_DEPT_CODESSA_LOOKUP_Definition###>
						case "LKP_SA_SALES_DEPT_CODES":
							return new LookupFormInfo(
								"IDS_DEPT_CODE_LOOKUP",
								null,
								si.UserRight.SA.Options.Codes.SalesDepartment,
								si.UserRight.SA.Options.Codes.SalesDepartment,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_SALES_DEPT_CODES</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strDeptCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DEPARTMENT_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_SALES_DEPT_CODESSA_LOOKUP_Definition###>
												//<###LKP_SA_SALESPERSONCODESA_LOOKUP_Definition###>
						case "LKP_SA_SALESPERSONCODE":
							return new LookupFormInfo(
								"IDS_SALESPERSONCODELOOKUP",
								null,
								si.UserRight.SA.Options.Codes.SalesPerson,
								si.UserRight.SA.Options.Codes.SalesPerson,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_SALESPERSONCODE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strSalesPerson</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SALESPERSONCODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_SALESPERSONCODESA_LOOKUP_Definition###>
												//<###LKP_SA_SCREEN_HEADSA_LOOKUP_Definition###>
						case "LKP_SA_SCREEN_HEAD":
							return new LookupFormInfo(
								"IDS_SA_SALES_ENTRY_LAYOUT_CODE_LOOKUP",
								null,
								si.UserRight.SA.Options.SetupSalesEntryScreen,
								si.UserRight.SA.Options.SetupSalesEntryScreen,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_SCREEN_HEAD</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strScreenCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LAYOUT_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>45</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>12</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>ID_ENTRY_WINDOW</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_SCREEN_HEADSA_LOOKUP_Definition###>
												//<###LKP_SA_TAX_CODESA_LOOKUP_Definition###>
						case "LKP_SA_TAX_CODE":
							return new LookupFormInfo(
								"IDS_TAX_CODE_LOOKUP",
								null,
								si.UserRight.SA.Options.Codes.SalesTax,
								si.UserRight.SA.Options.Codes.SalesTax,
								"<ROOT><GENERALINFO><strLookup>LKP_SA_TAX_CODE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strTaxCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TAX_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SA_TAX_CODESA_LOOKUP_Definition###>
												//<###LKP_SAE_OE_HOLD_TRANSACTIONSA_LOOKUP_Definition###>
						case "LKP_SAE_OE_HOLD_TRANSACTION":
							return new LookupFormInfo(
								"IDS_LKP_SAE_OE_HOLD_TRANSACTION",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SAE_OE_HOLD_TRANSACTION</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strAltTenderCode</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>35</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SAF_ALTERNATE_TENDER_CODE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>65</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBatchRegNo</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>6</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>3</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strPONo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>50</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>curSubTotal</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>12</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytTranTypeFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>3</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SAE_OE_HOLD_TRANSACTIONSA_LOOKUP_Definition###>
												//<###LKP_SAE_TRANS_LAYAWAYSA_LOOKUP_Definition###>
						case "LKP_SAE_TRANS_LAYAWAY":
							return new LookupFormInfo(
								"IDS_SAE_RETRIEVE_LAYAWAY",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SAE_TRANS_LAYAWAY</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBatchRegNo</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytTranTypeFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_PROMO_TYPE</ResourceID></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLayawayNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_LAYAWAYNO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>25</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUST_NAME2</ResourceID></COLUMNINFO><COLUMNINFO><strField>curPaymentAmount</strField><intMaxFieldWidth>12</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_AMOUNT</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SAE_TRANS_LAYAWAYSA_LOOKUP_Definition###>
												//<###LKP_SAE_TRANS_RECALL_OESA_LOOKUP_Definition###>
						case "LKP_SAE_TRANS_RECALL_OE":
							return new LookupFormInfo(
								"IDS_SE_RETRIEVE_OE_INVOICE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SAE_TRANS_RECALL_OE</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>0</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strBatchRegNo</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>14</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_BATCH</ResourceID></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_INVOICE_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPONo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_PROMPT_CUSTOMER_REQ_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUST_NAME2</ResourceID></COLUMNINFO><COLUMNINFO><strField>curTotalPayment</strField><intMaxFieldWidth>12</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TOTAL</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranTypeFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SAE_TRANS_RECALL_OESA_LOOKUP_Definition###>
												//<###LKP_SAE_TRANS_WOSA_LOOKUP_Definition###>
						case "LKP_SAE_TRANS_WO":
							return new LookupFormInfo(
								"IDS_RETRIEVE_SALE_INVOICE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SAE_TRANS_WO</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBatchRegNo</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>14</intFormatType><intWidth>15</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_POSTED_UNPOSTED</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_INVOICE_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPONo</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_PROMPT_CUSTOMER_REQ_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUST_NAME2</ResourceID></COLUMNINFO><COLUMNINFO><strField>curTotalPayment</strField><intMaxFieldWidth>25</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TOTAL</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranTypeFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SAE_TRANS_WOSA_LOOKUP_Definition###>
												//<###LKP_SAE_TRANSACTIONSA_LOOKUP_Definition###>
						case "LKP_SAE_TRANSACTION":
							return new LookupFormInfo(
								"IDS_RETRIEVE_SALE_INVOICE",
								null,
								false,
								false,
								"<ROOT><GENERALINFO><strLookup>LKP_SAE_TRANSACTION</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>intTransactionNumber</strField><intMaxFieldWidth>10</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>15</intFormatType><intWidth>10</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TRANS_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strLocation</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>BLANK</ResourceID></COLUMNINFO><COLUMNINFO><strField>strBatchRegNo</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>bytModule</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO><COLUMNINFO><strField>strInvoiceNo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_INVOICE_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustomer</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUSTOMER_NO</ResourceID></COLUMNINFO><COLUMNINFO><strField>strPONo</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_PROMPT_CUSTOMER_REQ_NUMBER</ResourceID></COLUMNINFO><COLUMNINFO><strField>strCustName</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_CUST_NAME2</ResourceID></COLUMNINFO><COLUMNINFO><strField>curTotalPayment</strField><intMaxFieldWidth>12</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>1</intFormatType><intWidth>20</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_TOTAL</ResourceID></COLUMNINFO><COLUMNINFO><strField>bytTranTypeFlag</strField><intMaxFieldWidth>20</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>0</intWidth><bytOrderBy>0</bytOrderBy></COLUMNINFO></ROOT>");
						//</###LKP_SAE_TRANSACTIONSA_LOOKUP_Definition###>
												//<###LKP_SHIP_VIASA_LOOKUP_Definition###>
						case "LKP_SHIP_VIA":
							return new LookupFormInfo(
								"IDS_SHIP_VIA_CODE_LOOKUP",
								null,
								si.UserRight.SA.Options.Codes.ShipVia,
								si.UserRight.SA.Options.Codes.ShipVia,
								"<ROOT><GENERALINFO><strLookup>LKP_SHIP_VIA</strLookup><strModule>SA</strModule></GENERALINFO><COLUMNINFO><strField>strShipViaCode</strField><intMaxFieldWidth>6</intMaxFieldWidth><bolPrimaryKey>true</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>30</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_SA_SHIP_VIA_CODE_LABEL</ResourceID></COLUMNINFO><COLUMNINFO><strField>strDescription</strField><intMaxFieldWidth>50</intMaxFieldWidth><bolPrimaryKey>false</bolPrimaryKey><intFormatType>4</intFormatType><intWidth>70</intWidth><bytOrderBy>0</bytOrderBy><ResourceID>IDS_DESCRIPTION</ResourceID></COLUMNINFO></ROOT>");
						//</###LKP_SHIP_VIASA_LOOKUP_Definition###>
						//</###SA_LOOKUPDICT_Definition###>
            }
            return null;
        }

        #endregion

        #region Properties =======================================================

        /// <summary>
        /// reference to the System Information Class
        /// </summary>
        static protected CMCommon.Settings.SystemInformation si
        {
            get
            {
                return CMCommon.Settings.SystemInformation.si;
            }
        }

        /// <summary>
        ///
        /// </summary>
        public string CaptionID { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string HeaderID { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool ViewSecurity { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool AddSecurity { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string ColumnXML { get; set; }
        /// <summary>
        ///
        /// </summary>
        public Module Module { get; set; }

        #endregion
    }
}
