using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using DiagGen.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace DiagGen;

public class XML2AWLSDF
{
	private FormMain GUI;

	private string _strAddNamespaceNsAWL;

	private string _strAddNamespaceNsKOP;

	private string _strAddNamespaceNsIF;

	public long intArraySize;

	public long intArraySize2;

	public string[] arrLabels_strLabelName;

	public string[] arrParts_strAccessType;

	public string[] arrParts_strAccessScope;

	public string[] arrParts_strAccessSymbolName;

	public string[] arrParts_strAccessSymbolNameAbsolut;

	public string[] arrParts_strAccessSearchSymbolName;

	public string[] arrParts_strAccessSymbolName_Anfang;

	public string[] arrParts_strAccessSymbolName_Rest;

	public string[] arrParts_strAccessSymbolName_Teil1;

	public string[] arrParts_strAccessSymbolName_Teil2;

	public string[] arrParts_strAccessSymbolName_Teil3;

	public string[] arrParts_strAccessLabelName;

	public string[] arrParts_strAccess_Symbol_Address_Informative;

	public string[] arrParts_strAccess_Symbol_Address_BitOffset;

	public string[] arrParts_strAccess_Symbol_Address_Type;

	public string[] arrParts_strAccess_Symbol_Address_Area;

	public string[] arrParts_strAccess_Symbol_Address_BlockNumber;

	public string[] arrParts_strAccessSymbolNameKennung;

	public string[] arrParts_strAccessConstantFormat;

	public string[] arrParts_strAccessConstant;

	public string[] arrParts_strCall_CallInfo_Name;

	public string[] arrParts_strCall_CallInfo_BlockType;

	public string[] arrParts_strCall_CallInfo_IntegerAttribute_Name;

	public string[] arrParts_strCall_CallInfo_IntegerAttribute_Informative;

	public string[] arrParts_strCall_CallInfo_IntegerAttribute_Blocknumber;

	public string[,] arrParts_strCall_Parameter_Name;

	public string[,] arrParts_strCall_Parameter_Type;

	public string[,] arrParts_strCall_Parameter_Section;

	public string[] arrParts_strPartGate;

	public string[] arrParts_strPartGateOriginal;

	public int[] arrParts_intPartGateOutInUID;

	public int[] arrParts_intPartGateOutInLfdNr;

	public int[] arrParts_intCounterOder;

	public long[] arrParts_intOderIndex1Klammerebene;

	public string[] arrParts_strPartNegated_PinName;

	public string[] arrParts_strPartTemplateValueName;

	public string[] arrParts_strPartTemplateValueType;

	public string[] arrParts_strPartTemplateValueTypeValue;

	public long[] arrParts_intPartTemplateValueIntValue;

	public string[] arrParts_strPartGateKonnektor;

	public int intPartsHoechsteUID;

	public string[] arrWires_strPartConPinName;

	public string[] arrWires_strPartConPinName_InNr;

	public long[] arrWires_intPartConUID_In;

	public long[] arrWires_intPartConUID_Vorgaenger;

	public long[] arrWires_intPartConUID_Out_CountIn;

	public long[] arrWires_intPartConOut_ListeIn;

	public long[] arrWires_intPartConOut_ListeAWL;

	public long[] arrWires_intPartConUID_Powerrail_Count;

	public long[] arrWires_intPartConUID_Powerrail_ListIn;

	public long[] arrWires_intPartConUID_Operand;

	public long[] arrWires_intPartConUID_In_IdentCon;

	public long[] arrWires_intPartConUID_In1_IdentCon;

	public long[] arrWires_intPartConUID_In2_IdentCon;

	public long[] arrWires_intPartConUID_Out1_IdentCon;

	public long[] arrWires_intPartConUID_Dest_IdentCon;

	public long[] arrWires_intPartConUID_K_IdentCon;

	public string[,] arrWires_strNameCon_Name;

	public string[,] arrWires_strIdentCon_UID;

	public long intZaehlerGenerieteLabels;

	public long[] arrWireOut;

	public long[] arrWireOutInUId;

	public long[] arrWireOutInLfdNr;

	public long[] arrWirePowerRail;

	public long[] arrWireOutStartIndex;

	public long[] arrWireOutEndeOderUID;

	public long[] arrWireOutABrackOderUID;

	public long[] arrWireOutEndeOderUIDLfdNr;

	public long[] arrWireOutEndeCoilUID;

	public long[] arrWireOutLADAUX;

	public long[] arrWireOutInfo;

	public long[,] arrWireOutInOrUID;

	public long[,] arrWireOutInOrInLfdNr;

	public long[,] arrWireOutInOrUIDBracket;

	public long[,] arrWireOutInOrInLfdNrBracket;

	public long[,] arrWireOutInOrUIDAwlABrack;

	public long[,] arrWireOutInOrInLfdNrAwlABrack;

	public long[,] arrWireOutInOrUIDAwlABrackBracket;

	public long[,] arrWireOutInOrLfdNrAwlABrackBracket;

	public long[] arrWireOutInOrUIDZaehlerAwlABrack;

	public long[] arrKlammerEbenePartconUId;

	public long[] arrKlammerEbeneAnzOderZweige;

	public long[] arrAnzAnweisImOderZweige;

	public long intletzterIndex_ArrWireOut;

	public long intletzterIndex_ArrWireOutAnzahl;

	public long intletzterIndex_ArrWireOutAnzahlENO;

	public long intletzterIndex_ArrWirePowerRail;

	public long intZeigerAWLNextLine;

	public string strPartConPinName_InNr;

	public long intZaehlerCoilMove;

	public bool blnZuweisUswVorhanden;

	public bool blnUnzAnwVorhanden;

	public long intPartConOut_ListeIn_letzterEintrag;

	public long intPartConOut_ListeIn_LesezeigerAWL;

	public long intPartConOut_ListeAWL_letzterEintrag;

	public long intPartConOut_ListeAWL_LesezeigerAWL;

	public long intStartIndex_arrWireOutPowerRail;

	public long intPartConPowerRail_ListeIn_letzterEintrag;

	public long intPartConPowerRail_ListeIn_LesezeigerAWL;

	public long[] arrWireAWL;

	public long[] arrWireAWLIndexABRACK;

	public long[] arrWireAWLKorr;

	public long[] arrWireAWLKLammerEbene;

	public long[] arrWireAWLPowerRailNo;

	public long intPartConUIdStart;

	public long intIndex_strPartGate_KlammerZu;

	public long intIndex_strPartGate_UndKlammerAuf;

	public long intIndex_strPartGate_LADAUXout;

	public long intIndex_strPartGate_LADAUXin;

	public long intIndex_strPartGate_DeleteAwlLine;

	public long intIndex_strPartGate_1Contact;

	public string strOperandLADAux;

	public long strFBNr;

	public long intFBNr;

	public int intSKNr;

	public string strSKName;

	public long intLADZeile;

	public long intNWZeile;

	public string strFehlerTextKOPnichtUebersetzbar;

	public bool blnAbbruchNWzuGross;

	public long intMultilinTxt_Count;

	public string[] arrstrMultilinTxt_Sprache;

	public string[] arrstrMultilinTxt_Text;

	public string strAkutelleMultiLanguage;

	public long lngAnzahlTags;

	public string[] arrTags_strSymbol;

	public string[] arrTags_strAddress;

	public string[] arrTags_strAddressSDF;

	public string[] arrTags_strAddressAWL;

	public string[] arrTags_strDataType;

	public string[] arrTags_strComment;

	public const string str80Blanks = "                                                                                ";

	public long lngAnzahlTagsDB;

	public string[] arrTagsDB_strSymbol;

	public string[] arrTagsDB_strAddress;

	public string[] arrTagsDB_strAddressSDF;

	public string[] arrTagsDB_strAddressAWL;

	public string[] arrTagsDB_strDataType;

	public string[] arrTagsDB_strComment;

	public string[] arrstrSeqFBName;

	public string[] arrstrSeqDBName;

	public bool blnDetailausgabe;

	public bool blnStatusausgabe;

	public bool blnInfoDatei;

	public string arrstrLoad;

	public int intSeqNoAnzLocalVariable;

	public int intUBoundarrstrSeqNoLocalVariable;

	public string[] arrstrSeqNoLocalVariableName;

	public string[] arrstrSeqNoLocalVariableValue;

	public int intFC975AnzLocalVariable;

	public int intUBoundarrstrFC975LocalVariable;

	public string[] arrstrFC975LocalVariableSeq;

	public string[] arrstrFC975LocalVariableStep;

	public string[] arrstrFC975LocalVariableExtSync;

	public string strFC975LocalVariableSeqAktiv;

	public string strFC975LocalVariableStepAktiv;

	public string strFC975LocalVariableExtSyncAktiv;

	public bool blnFC975LocalVariableAssignAktiv;

	public string strAktuellNWTitle;

	public string strAktuellFBNameNWTitle;

	public string strAktuellNWComment;

	public string strAktuellFBNameNWComment;

	public bool blnSWCheck_PulseOMSync;

	public bool blnSWCheck_PulseOMSync_AnfMeld;

	public bool blnLastNetwork;

	public string[] arrstrFBStaticName;

	public string[] arrstrFBStaticDataType;

	public string[] arrstrFBStaticDataTypeAbsolut;

	public string[] arrstrFBStaticDataIntgerAttribut;

	public string[] arrstrFBStaticDataIntgerAttributName;

	public string[] arrstrFBStaticDataIntgerAttributSystemDefined;

	public string[] arrstrFBStaticDataIntgerAttributInformative;

	public string[] arrstrFBStaticAddressAbsolut;

	public string arrstrFBStaticAddressAbsolutDBNr;

	public string[] arrstrFBStaticAddressAbsolutByteNr;

	public string[] arrstrFBStaticAddressAbsolutBitNr;

	public string[] arrstrFBStaticDataComment;

	public int intLetzteSKNr;

	public string strLetzteAWLZeile;

	public int intLetzterSchritt;

	public int[] arrintVerzeig;

	private string[,,,,] arrstr_CSVInfo;

	private string strAddNamespaceNsAWL
	{
		get
		{
			if (string.IsNullOrEmpty(_strAddNamespaceNsAWL))
			{
				switch (Resolver.Version)
				{
				case "14.0":
					_strAddNamespaceNsAWL = "http://www.siemens.com/automation/Openness/SW/NetworkSource/StatementList/v1";
					break;
				case "15.0":
					_strAddNamespaceNsAWL = "http://www.siemens.com/automation/Openness/SW/NetworkSource/StatementList/v2";
					break;
				case "15.1":
					_strAddNamespaceNsAWL = "http://www.siemens.com/automation/Openness/SW/NetworkSource/StatementList/v3";
					break;
				case "16.0":
					_strAddNamespaceNsAWL = "http://www.siemens.com/automation/Openness/SW/NetworkSource/StatementList/v4";
					break;
				}
			}
			return _strAddNamespaceNsAWL;
		}
	}

	private string strAddNamespaceNsKOP
	{
		get
		{
			if (string.IsNullOrEmpty(_strAddNamespaceNsKOP))
			{
				switch (Resolver.Version)
				{
				case "14.0":
					_strAddNamespaceNsKOP = "http://www.siemens.com/automation/Openness/SW/NetworkSource/FlgNet/v1";
					break;
				case "15.0":
					_strAddNamespaceNsKOP = "http://www.siemens.com/automation/Openness/SW/NetworkSource/FlgNet/v2";
					break;
				case "15.1":
					_strAddNamespaceNsKOP = "http://www.siemens.com/automation/Openness/SW/NetworkSource/FlgNet/v3";
					break;
				case "16.0":
					_strAddNamespaceNsKOP = "http://www.siemens.com/automation/Openness/SW/NetworkSource/FlgNet/v4";
					break;
				}
			}
			return _strAddNamespaceNsKOP;
		}
	}

	private string strAddNamespaceNsIF
	{
		get
		{
			if (string.IsNullOrEmpty(_strAddNamespaceNsIF))
			{
				switch (Resolver.Version)
				{
				case "14.0":
					_strAddNamespaceNsIF = "http://www.siemens.com/automation/Openness/SW/Interface/v2";
					break;
				case "15.0":
					_strAddNamespaceNsIF = "http://www.siemens.com/automation/Openness/SW/Interface/v3";
					break;
				case "15.1":
					_strAddNamespaceNsIF = "http://www.siemens.com/automation/Openness/SW/Interface/v3";
					break;
				case "16.0":
					_strAddNamespaceNsIF = "http://www.siemens.com/automation/Openness/SW/Interface/v4";
					break;
				}
			}
			return _strAddNamespaceNsIF;
		}
	}

	public XML2AWLSDF(ref FormMain inGUI)
	{
		arrParts_strCall_Parameter_Name = new string[2, 2];
		arrParts_strCall_Parameter_Type = new string[2, 2];
		arrParts_strCall_Parameter_Section = new string[2, 2];
		arrWires_strNameCon_Name = new string[2, 2];
		arrWires_strIdentCon_UID = new string[2, 2];
		arrWireOutInOrUID = new long[2, 2];
		arrWireOutInOrInLfdNr = new long[2, 2];
		arrWireOutInOrUIDBracket = new long[2, 2];
		arrWireOutInOrInLfdNrBracket = new long[2, 2];
		arrWireOutInOrUIDAwlABrack = new long[2, 2];
		arrWireOutInOrInLfdNrAwlABrack = new long[2, 2];
		arrWireOutInOrUIDAwlABrackBracket = new long[2, 2];
		arrWireOutInOrLfdNrAwlABrackBracket = new long[2, 2];
		arrstrSeqFBName = new string[2001];
		arrstrSeqDBName = new string[2001];
		GUI = inGUI;
	}

	private object WriteStrFB(ref StreamWriter ErrorZielDatei, ref string[] arrstr_KeyWords, ref string[,] arrstrFB, ref string[,] arrstrFBInfo, ref string[,] arrstrFBInfoZ, ref long[,] arrlngFBInfo, ref long[,] arrlngFBInfoZ, ref string[,] arrstrSKInfo, ref string[,] arrstrSKInfoZ, ref long[,] arrlngSKInfo, ref long[,] arrlngSKInfoZ, string strAWLZeile, ref string[,] arrstrSKVerweigung)
	{
		string text = null;
		checked
		{
			object result = default;
			try
			{
				text = Conversions.ToString(100);
				int num = (int)arrlngFBInfo[0, 0];
				int num2 = (int)arrlngFBInfo[0, 0];
				int num3 = (int)arrlngFBInfo[0, 2];
				int num4 = (int)arrlngFBInfo[0, 1];
				num = (int)arrlngFBInfo[0, 0];
				num4 = (int)arrlngFBInfo[0, 1];
				num2 = (int)arrlngFBInfo[0, 2];
				num3 = (int)arrlngFBInfo[0, 3];
				arrlngFBInfo[intSKNr, 0] = arrlngFBInfo[intSKNr, 0] + 1;
				long num5 = Information.UBound(arrstrFB, 2);
				if (Information.UBound(arrstrFB, 2) < arrlngFBInfo[intSKNr, 0])
				{
					arrstrFB = (string[,])Utils.CopyArray(arrstrFB, new string[num3 + 1, (int)(num5 + 10000) + 1]);
				}
				arrstrFB[intSKNr, (int)arrlngFBInfo[intSKNr, 0]] = strAWLZeile;
				arrstrFB[intSKNr, 0] = Conversions.ToString(arrlngFBInfo[intSKNr, 0]);
				text = Conversions.ToString(101);
				if (Strings.InStr(strAWLZeile, "L     #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[3]) > 0)
				{
					arrlngSKInfo[intSKNr, 258] = arrlngFBInfo[intSKNr, 0];
					arrstrSKInfo[intSKNr, 258] = strAWLZeile;
				}
				text = Conversions.ToString(102);
				if (((Strings.InStr(strAWLZeile, "JL") > 0) | ((Strings.InStr(strAWLZeile, "SPL") > 0) & (Operators.CompareString(arrstrSKInfo[intSKNr, 259], "", TextCompare: false) == 0))) && ((arrlngFBInfo[intSKNr, 0] >= 1) & (arrlngSKInfo[intSKNr, 258] == arrlngFBInfo[intSKNr, 0] - 1)))
				{
					arrlngSKInfo[intSKNr, 259] = arrlngFBInfo[intSKNr, 0];
					int num6 = Strings.Len(strAWLZeile);
					for (int i = 13; i <= num6 && Operators.CompareString(Strings.Mid(strAWLZeile, i, 1), ";", TextCompare: false) != 0; i++)
					{
						arrstrSKInfo[intSKNr, 259] = arrstrSKInfo[intSKNr, 259] + Strings.Mid(strAWLZeile, i, 1);
					}
				}
				text = Conversions.ToString(103);
				if (((arrlngSKInfo[intSKNr, 259] > 0) & (arrlngSKInfo[intSKNr, 260] == 0)) && ((Operators.CompareString(strAWLZeile, null, TextCompare: false) != 0) & (Operators.CompareString(strAWLZeile, "", TextCompare: false) != 0) & (Operators.CompareString(strAWLZeile, "NETWORK", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(strAWLZeile, 5), "TITLE", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(strAWLZeile, 4), "    ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(strAWLZeile, 2), "//", TextCompare: false) != 0)) && Operators.CompareString(Strings.Left(strAWLZeile, Strings.Len(arrstrSKInfo[intSKNr, 259])), arrstrSKInfo[intSKNr, 259], TextCompare: false) == 0)
				{
					arrlngSKInfo[intSKNr, 260] = arrlngFBInfo[intSKNr, 0];
					arrstrSKInfo[intSKNr, 260] = strAWLZeile;
				}
				text = Conversions.ToString(104);
				if (((arrlngSKInfo[intSKNr, 259] > 0) & (arrlngSKInfo[intSKNr, 260] == 0)) && ((Operators.CompareString(strAWLZeile, null, TextCompare: false) != 0) & (Operators.CompareString(strAWLZeile, "", TextCompare: false) != 0) & (Operators.CompareString(strAWLZeile, "NETWORK", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(strAWLZeile, 5), "TITLE", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(strAWLZeile, 4), "    ", TextCompare: false) == 0) & (Operators.CompareString(Strings.Left(strAWLZeile, 2), "//", TextCompare: false) != 0)) && ((Strings.InStr(strAWLZeile, "JU") > 0) | (Strings.InStr(strAWLZeile, "SPA") > 0)))
				{
					arrlngSKInfo[intSKNr, 257] = arrlngSKInfo[intSKNr, 257] + 1;
					arrstrSKInfo[intSKNr, 257] = Conversions.ToString(arrlngSKInfo[intSKNr, 257]);
					int num7 = Strings.Len(strAWLZeile);
					for (int j = 13; j <= num7 && Operators.CompareString(Strings.Mid(strAWLZeile, j, 1), ";", TextCompare: false) != 0; j++)
					{
						arrstrSKInfo[intSKNr, (int)(arrlngSKInfo[intSKNr, 257] - 1)] = arrstrSKInfo[intSKNr, (int)(arrlngSKInfo[intSKNr, 257] - 1)] + Strings.Mid(strAWLZeile, j, 1);
					}
				}
				text = Conversions.ToString(200);
				if ((Operators.CompareString(strAWLZeile, null, TextCompare: false) != 0) & (Operators.CompareString(strAWLZeile, "", TextCompare: false) != 0) & (Operators.CompareString(strAWLZeile, "NETWORK", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(strAWLZeile, 5), "TITLE", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(strAWLZeile, 4), "    ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(strAWLZeile, 2), "//", TextCompare: false) != 0))
				{
					long num8 = arrlngSKInfo[intSKNr, 257] - 1;
					for (long num9 = 0L; num9 <= num8; num9++)
					{
						string text2 = Strings.Left(strAWLZeile, Strings.Len(arrstrSKInfo[intSKNr, (int)num9]));
						if (Operators.CompareString(Strings.Left(strAWLZeile, Strings.Len(arrstrSKInfo[intSKNr, (int)num9])), arrstrSKInfo[intSKNr, (int)num9], TextCompare: false) == 0)
						{
							arrlngSKInfo[intSKNr, (int)num9] = arrlngFBInfo[intSKNr, 0];
							arrlngSKInfo[intSKNr, 269] = num9;
							arrstrSKInfo[intSKNr, 273] = strAktuellNWTitle;
							arrstrSKInfo[intSKNr, 274] = strAktuellNWComment;
							arrstrSKInfo[intSKNr, 275] = strAktuellFBNameNWTitle;
							arrstrSKInfo[intSKNr, 276] = strAktuellFBNameNWComment;
							arrstrSKInfo[intSKNr, 261] = "";
							arrstrSKInfo[intSKNr, 262] = "";
							arrstrSKInfo[intSKNr, 263] = "";
							arrstrSKInfo[intSKNr, 264] = "";
							arrstrSKInfo[intSKNr, 265] = "";
							arrstrSKInfo[intSKNr, 266] = "";
							arrstrSKInfo[intSKNr, 267] = "";
							arrstrSKInfo[intSKNr, 268] = "";
							arrstrSKInfo[intSKNr, 270] = "";
							arrstrSKInfo[intSKNr, 271] = "";
							arrstrSKInfo[intSKNr, 277] = "";
							arrstrSKInfo[intSKNr, 278] = "";
							arrstrSKInfo[intSKNr, 279] = "";
							arrlngSKInfo[intSKNr, 261] = 0L;
							arrlngSKInfo[intSKNr, 262] = 0L;
							arrlngSKInfo[intSKNr, 263] = 0L;
							arrlngSKInfo[intSKNr, 264] = 0L;
							arrlngSKInfo[intSKNr, 265] = 0L;
							arrlngSKInfo[intSKNr, 266] = 0L;
							arrlngSKInfo[intSKNr, 267] = 0L;
							arrlngSKInfo[intSKNr, 268] = 0L;
							arrlngSKInfo[intSKNr, 270] = 0L;
							arrlngSKInfo[intSKNr, 271] = 0L;
							arrlngSKInfo[intSKNr, 277] = 0L;
							arrlngSKInfo[intSKNr, 278] = 0L;
							arrlngSKInfo[intSKNr, 279] = 0L;
							break;
						}
					}
					num5 = Conversions.ToLong(arrstrSKInfoZ[140, 0]) + 2;
					if (num5 > Information.UBound(arrstrSKInfo))
					{
						num5 = Information.UBound(arrstrSKInfo);
					}
					arrstrSKInfoZ[140, 0] = Conversions.ToString(0);
					long num10 = num5;
					for (long num9 = 1L; num9 <= num10; num9++)
					{
						arrstrSKInfoZ[140, (int)num9] = "";
					}
				}
				if (arrlngSKInfo[intSKNr, 269] == 0L)
				{
					arrintVerzeig = new int[num4 + 1];
				}
				if (arrlngSKInfo[intSKNr, 269] > 0)
				{
					if ((arrlngSKInfo[intSKNr, 269] != intLetzterSchritt) & (intLetzterSchritt > 0))
					{
						if (Operators.CompareString(arrstrSKVerweigung[intSKNr, intLetzterSchritt], "", TextCompare: false) != 0)
						{
							int num11 = (int)arrlngSKInfo[intSKNr, 269];
							bool flag = false;
							long num12 = arrintVerzeig[0];
							for (long num9 = 1L; num9 <= num12; num9++)
							{
								if (arrintVerzeig[(int)num9] == num11)
								{
									flag = true;
								}
							}
							if (Strings.InStr(strAWLZeile, ": NOP   0;") == 0 && !flag)
							{
								arrstrSKVerweigung[intSKNr, intLetzterSchritt] = Conversions.ToString(arrlngSKInfo[intSKNr, 269]) + ", " + arrstrSKVerweigung[intSKNr, intLetzterSchritt];
							}
						}
						arrintVerzeig = new int[num4 + 1];
					}
					if (Strings.InStr(strAWLZeile, "T     #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[19]) > 0 && Operators.CompareString(Strings.Left(strLetzteAWLZeile, 12), "      L     ", TextCompare: false) == 0)
					{
						int num13 = Strings.InStr(strLetzteAWLZeile, ";");
						if (num13 > 13)
						{
							string text2 = Strings.Mid(strLetzteAWLZeile, 13, num13 - 13);
							int num11 = (int)Math.Round(Conversion.Val(text2));
							bool flag = false;
							long num14 = arrintVerzeig[0];
							for (long num9 = 1L; num9 <= num14; num9++)
							{
								if (arrintVerzeig[(int)num9] == num11)
								{
									flag = true;
								}
							}
							if (!flag && Conversion.Val(text2) > 0.0)
							{
								arrintVerzeig[0] = arrintVerzeig[0] + 1;
								arrintVerzeig[arrintVerzeig[0]] = num11;
								if (Operators.CompareString(arrstrSKVerweigung[intSKNr, (int)arrlngSKInfo[intSKNr, 269]], "", TextCompare: false) == 0)
								{
									arrstrSKVerweigung[intSKNr, (int)arrlngSKInfo[intSKNr, 269]] = text2;
								}
								else
								{
									arrstrSKVerweigung[intSKNr, (int)arrlngSKInfo[intSKNr, 269]] = arrstrSKVerweigung[intSKNr, (int)arrlngSKInfo[intSKNr, 269]] + ", " + text2;
								}
							}
						}
					}
				}
				if (Operators.CompareString(arrstr_KeyWords[10], "CrossRefYes", TextCompare: false) == 0)
				{
					text = Conversions.ToString(300);
					if (((Operators.CompareString(Strings.Mid(strAWLZeile, 7, 6), "=     ", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(strAWLZeile, 7, 6), "S     ", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(strAWLZeile, 7, 6), "R     ", TextCompare: false) == 0)) & (Operators.CompareString(Strings.Mid(strAWLZeile, 13, 1), "#", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(strAWLZeile, 7), "TITLE =", TextCompare: false) != 0))
					{
						long num15 = Conversions.ToLong(arrstrFBInfo[0, intSKNr]) + 1;
						text = Conversions.ToString(301);
						num5 = Information.UBound(arrstrFBInfo, 2);
						if (Information.UBound(arrstrFBInfo, 2) <= num15 + 2)
						{
							arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num2 + 1, (int)(num5 + 10000) + 1]);
							arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num + 1, (int)(num5 + 10000) + 1]);
							arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num2 + 1, (int)(num5 + 10000) + 1]);
							arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num + 1, (int)(num5 + 10000) + 1]);
						}
						long num16 = Conversions.ToLong(arrstrFBInfo[intSKNr, 0]) + 1;
						long num17 = num16;
						arrlngFBInfo[intSKNr, (int)num15] = arrlngFBInfo[intSKNr, 0];
						arrstrFBInfo[0, intSKNr] = Conversions.ToString(num15);
						string text3 = Strings.Mid(strAWLZeile, 13, Strings.InStr(strAWLZeile, ";") - 13);
						text = Conversions.ToString(302);
						num5 = Information.UBound(arrstrFBInfo, 2);
						if (Information.UBound(arrstrFBInfo, 2) <= num17 + 2)
						{
							arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num2 + 1, (int)(num5 + 10000) + 1]);
							arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num + 1, (int)(num5 + 10000) + 1]);
							arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num2 + 1, (int)(num5 + 10000) + 1]);
							arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num + 1, (int)(num5 + 10000) + 1]);
						}
						arrstrFBInfo[intSKNr, (int)(num17 + 1)] = text3;
						num17++;
						text = Conversions.ToString(303);
						num5 = Information.UBound(arrstrFBInfo, 2);
						if (Information.UBound(arrstrFBInfo, 2) <= num17 + 2)
						{
							arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num2 + 1, (int)(num5 + 10000) + 1]);
							arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num + 1, (int)(num5 + 10000) + 1]);
							arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num2 + 1, (int)(num5 + 10000) + 1]);
							arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num + 1, (int)(num5 + 10000) + 1]);
						}
						text = Conversions.ToString(304);
						for (long num9 = arrlngFBInfo[intSKNr, 0]; num9 >= 1; num9 += -1)
						{
							string text2 = arrstrFB[intSKNr, (int)num9];
							if (num17 > num16 + 2 && ((Operators.CompareString(Strings.Mid(text2, 7, 6), "=     ", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(text2, 7, 6), "S     ", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(text2, 7, 6), "R     ", TextCompare: false) == 0)))
							{
								break;
							}
							num17++;
							num5 = Information.UBound(arrstrFBInfo, 2);
							if (Information.UBound(arrstrFBInfo, 2) <= num17 + 2)
							{
								arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num2 + 1, (int)(num5 + 10000) + 1]);
								arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num + 1, (int)(num5 + 10000) + 1]);
								arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num2 + 1, (int)(num5 + 10000) + 1]);
								arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num + 1, (int)(num5 + 10000) + 1]);
							}
							arrstrFBInfo[intSKNr, (int)num17] = arrstrFB[intSKNr, (int)num9];
							if (Operators.CompareString(arrstrFB[intSKNr, (int)num9], "NETWORK", TextCompare: false) == 0)
							{
								break;
							}
						}
						arrstrFBInfo[intSKNr, (int)num16] = Conversions.ToString(num17);
						arrstrFBInfo[intSKNr, 0] = Conversions.ToString(num17);
						text = Conversions.ToString(310);
						num15 = Conversions.ToLong(arrstrFBInfoZ[129, 0]) + 1;
						num5 = Information.UBound(arrstrFBInfo, 2);
						if (Information.UBound(arrstrFBInfo, 2) <= num15 + 2)
						{
							arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num2 + 1, (int)(num5 + 10000) + 1]);
							arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num + 1, (int)(num5 + 10000) + 1]);
							arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num2 + 1, (int)(num5 + 10000) + 1]);
							arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num + 1, (int)(num5 + 10000) + 1]);
						}
						arrstrFBInfoZ[129, 0] = Conversions.ToString(num15);
						arrstrFBInfoZ[129, (int)num15] = text3;
						arrstrFBInfoZ[135, (int)num15] = strAktuellNWTitle;
						arrstrFBInfoZ[136, (int)num15] = strAktuellNWComment;
						long num18 = Conversions.ToLong(arrstrFBInfoZ[130, 0]) + 1;
						long num19 = num18;
						num18++;
						text = Conversions.ToString(311);
						num5 = Information.UBound(arrstrFBInfo, 2);
						if (Information.UBound(arrstrFBInfo, 2) <= num18 + 2)
						{
							arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num2 + 1, (int)(num5 + 10000) + 1]);
							arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num + 1, (int)(num5 + 10000) + 1]);
							arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num2 + 1, (int)(num5 + 10000) + 1]);
							arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num + 1, (int)(num5 + 10000) + 1]);
						}
						text = Conversions.ToString(312);
						long num20 = num17;
						long num21 = num16 + 2;
						for (long num9 = num20; num9 >= num21; num9 += -1)
						{
							if ((Operators.CompareString(arrstrFBInfo[intSKNr, (int)num9], "NETWORK", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(arrstrFBInfo[intSKNr, (int)num9], 5), "TITLE", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(arrstrFBInfo[intSKNr, (int)num9], 2), "//", TextCompare: false) != 0))
							{
								arrstrFBInfoZ[130, (int)num18] = arrstrFBInfo[intSKNr, (int)num9];
								num18++;
								num5 = Information.UBound(arrstrFBInfo, 2);
								if (Information.UBound(arrstrFBInfo, 2) <= num17 + 2)
								{
									arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num2 + 1, (int)(num5 + 10000) + 1]);
									arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num + 1, (int)(num5 + 10000) + 1]);
									arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num2 + 1, (int)(num5 + 10000) + 1]);
									arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num + 1, (int)(num5 + 10000) + 1]);
								}
							}
						}
						text = Conversions.ToString(313);
						arrstrFBInfoZ[130, 0] = Conversions.ToString(Conversions.ToDouble(Conversions.ToString(num18)) - 1.0);
						arrstrFBInfoZ[130, (int)num19] = Conversions.ToString(Conversions.ToDouble(Conversions.ToString(num18)) - 1.0);
						arrlngFBInfoZ[129, (int)num15] = num19;
						text = Conversions.ToString(314);
					}
					text = Conversions.ToString(400);
					if ((arrlngSKInfo[intSKNr, 257] > 0) & (((Operators.CompareString(Strings.Mid(strAWLZeile, 7, 6), "=     ", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(strAWLZeile, 7, 6), "S     ", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(strAWLZeile, 7, 6), "R     ", TextCompare: false) == 0)) & (Operators.CompareString(arrstrSKInfo[intSKNr, 269], "SK", TextCompare: false) == 0)) & (Operators.CompareString(Strings.Left(strAWLZeile, 7), "TITLE =", TextCompare: false) != 0))
					{
						string text3 = Strings.Mid(strAWLZeile, 13, Strings.InStr(strAWLZeile, ";") - 13);
						string text4 = "";
						bool flag2 = default;
						if (arrlngSKInfo[intSKNr, 269] >= 0)
						{
							arrstrSKInfo[intSKNr, 272] = arrstrSKInfo[intSKNr, 270];
							arrstrSKInfo[intSKNr, 270] = strAWLZeile;
							arrstrSKInfo[intSKNr, 271] = text3;
							arrlngSKInfo[intSKNr, 272] = arrlngSKInfo[intSKNr, 270];
							arrlngSKInfo[intSKNr, 270] = arrlngFBInfo[intSKNr, 0];
							flag2 = false;
							bool flag3 = false;
							string left = text3;
							if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[4], TextCompare: false) == 0)
							{
								if (arrlngSKInfo[intSKNr, 266] != 0L)
								{
									text4 = ((arrlngSKInfo[intSKNr, 269] != 0L) ? ("sequence-no. " + Conversions.ToString(intSKNr) + " step " + Conversions.ToString(arrlngSKInfo[intSKNr, 269]) + " multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[4]) : ("sequence-no. " + Conversions.ToString(intSKNr) + " step permanent multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[4]));
								}
								arrlngSKInfo[intSKNr, 266] = arrlngFBInfo[intSKNr, 0];
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[5], TextCompare: false) == 0)
							{
								if (arrlngSKInfo[intSKNr, 261] != 0L)
								{
									text4 = ((arrlngSKInfo[intSKNr, 269] != 0L) ? ("sequence-no. " + Conversions.ToString(intSKNr) + " step " + Conversions.ToString(arrlngSKInfo[intSKNr, 269]) + " multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[5]) : ("sequence-no. " + Conversions.ToString(intSKNr) + " step permanent multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[5]));
								}
								arrlngSKInfo[intSKNr, 261] = arrlngFBInfo[intSKNr, 0];
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[6], TextCompare: false) == 0)
							{
								if (arrlngSKInfo[intSKNr, 268] != 0L)
								{
									text4 = ((arrlngSKInfo[intSKNr, 269] != 0L) ? ("sequence-no. " + Conversions.ToString(intSKNr) + " step " + Conversions.ToString(arrlngSKInfo[intSKNr, 269]) + " multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[6]) : ("sequence-no. " + Conversions.ToString(intSKNr) + " step permanent multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[6]));
								}
								arrlngSKInfo[intSKNr, 268] = arrlngFBInfo[intSKNr, 0];
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[7], TextCompare: false) == 0)
							{
								if (arrlngSKInfo[intSKNr, 267] != 0L)
								{
									text4 = ((arrlngSKInfo[intSKNr, 269] != 0L) ? ("sequence-no. " + Conversions.ToString(intSKNr) + " step " + Conversions.ToString(arrlngSKInfo[intSKNr, 269]) + " multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[7]) : ("sequence-no. " + Conversions.ToString(intSKNr) + " step permanent multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[7]));
								}
								arrlngSKInfo[intSKNr, 267] = arrlngFBInfo[intSKNr, 0];
								flag2 = true;
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[13], TextCompare: false) == 0)
							{
								if (arrlngSKInfo[intSKNr, 263] != 0L)
								{
									text4 = ((arrlngSKInfo[intSKNr, 269] != 0L) ? ("sequence-no. " + Conversions.ToString(intSKNr) + " step " + Conversions.ToString(arrlngSKInfo[intSKNr, 269]) + " multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[13]) : ("sequence-no. " + Conversions.ToString(intSKNr) + " step permanent multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[13]));
								}
								arrlngSKInfo[intSKNr, 263] = arrlngFBInfo[intSKNr, 0];
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[14], TextCompare: false) == 0)
							{
								if (arrlngSKInfo[intSKNr, 264] != 0L)
								{
									text4 = ((arrlngSKInfo[intSKNr, 269] != 0L) ? ("sequence-no. " + Conversions.ToString(intSKNr) + " step " + Conversions.ToString(arrlngSKInfo[intSKNr, 269]) + " multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[14]) : ("sequence-no. " + Conversions.ToString(intSKNr) + " step permanent multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[14]));
								}
								arrlngSKInfo[intSKNr, 264] = arrlngFBInfo[intSKNr, 0];
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[15], TextCompare: false) == 0)
							{
								if (arrlngSKInfo[intSKNr, 262] != 0L)
								{
									text4 = ((arrlngSKInfo[intSKNr, 269] != 0L) ? ("sequence-no. " + Conversions.ToString(intSKNr) + " step " + Conversions.ToString(arrlngSKInfo[intSKNr, 269]) + " multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[15]) : ("sequence-no. " + Conversions.ToString(intSKNr) + " step permanent multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[15]));
								}
								arrlngSKInfo[intSKNr, 262] = arrlngFBInfo[intSKNr, 0];
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[16], TextCompare: false) == 0)
							{
								if (arrlngSKInfo[intSKNr, 277] != 0L)
								{
									text4 = ((arrlngSKInfo[intSKNr, 269] != 0L) ? ("sequence-no. " + Conversions.ToString(intSKNr) + " step " + Conversions.ToString(arrlngSKInfo[intSKNr, 269]) + " multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[16]) : ("sequence-no. " + Conversions.ToString(intSKNr) + " step permanent multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[16]));
								}
								arrlngSKInfo[intSKNr, 277] = arrlngFBInfo[intSKNr, 0];
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[17], TextCompare: false) == 0)
							{
								if (arrlngSKInfo[intSKNr, 278] != 0L)
								{
									text4 = ((arrlngSKInfo[intSKNr, 269] != 0L) ? ("sequence-no. " + Conversions.ToString(intSKNr) + " step " + Conversions.ToString(arrlngSKInfo[intSKNr, 269]) + " multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[17]) : ("sequence-no. " + Conversions.ToString(intSKNr) + " step permanent multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[17]));
								}
								arrlngSKInfo[intSKNr, 278] = arrlngFBInfo[intSKNr, 0];
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[18], TextCompare: false) == 0)
							{
								if (arrlngSKInfo[intSKNr, 265] != 0L)
								{
									text4 = ((arrlngSKInfo[intSKNr, 269] != 0L) ? ("sequence-no. " + Conversions.ToString(intSKNr) + " step " + Conversions.ToString(arrlngSKInfo[intSKNr, 269]) + " multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[18]) : ("sequence-no. " + Conversions.ToString(intSKNr) + " step permanent multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[18]));
								}
								arrlngSKInfo[intSKNr, 265] = arrlngFBInfo[intSKNr, 0];
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[21], TextCompare: false) == 0)
							{
								if (arrlngSKInfo[intSKNr, 279] != 0L)
								{
									text4 = ((arrlngSKInfo[intSKNr, 269] != 0L) ? ("sequence-no. " + Conversions.ToString(intSKNr) + " step " + Conversions.ToString(arrlngSKInfo[intSKNr, 269]) + " multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[21]) : ("sequence-no. " + Conversions.ToString(intSKNr) + " step permanent multiple assignment from #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[21]));
								}
								arrlngSKInfo[intSKNr, 279] = arrlngFBInfo[intSKNr, 0];
							}
							else
							{
								flag3 = true;
								if (arrlngSKInfo[intSKNr, 269] > 0)
								{
									bool flag = false;
									num5 = Conversions.ToLong(arrstrSKInfoZ[140, 0]);
									if (Operators.CompareString(Strings.Mid(strAWLZeile, 7, 6), "=     ", TextCompare: false) == 0)
									{
										long num22 = num5;
										for (long num9 = 1L; num9 <= num22; num9++)
										{
											if (Operators.CompareString(arrstrSKInfoZ[140, (int)num9], text3, TextCompare: false) == 0)
											{
												text4 = "sequence-no. " + Conversions.ToString(intSKNr) + " step " + Conversions.ToString(arrlngSKInfo[intSKNr, 269]) + " multiple assignment from " + text3;
												flag = true;
												break;
											}
										}
									}
									if (!flag)
									{
										arrstrSKInfoZ[140, 0] = Conversions.ToString(num5 + 1);
										long num23 = Information.UBound(arrstrSKInfo);
										long num24 = Information.UBound(arrstrSKInfo, 2);
										long num25 = Information.UBound(arrstrSKInfoZ);
										if ((Information.UBound(arrstrSKInfo, 2) < num5 + 2) | (Information.UBound(arrstrSKInfoZ, 2) < num5 + 2))
										{
											arrstrSKInfo = (string[,])Utils.CopyArray(arrstrSKInfo, new string[(int)num23 + 1, (int)(num24 + 5000) + 1]);
											arrstrSKInfoZ = (string[,])Utils.CopyArray(arrstrSKInfoZ, new string[(int)num25 + 1, (int)(num24 + 5000) + 1]);
										}
										text = Conversions.ToString(450);
										arrstrSKInfoZ[140, (int)(num5 + 1)] = text3;
									}
									flag = false;
									num5 = Conversions.ToLong(arrstrSKInfoZ[141, 0]);
									if (Operators.CompareString(Strings.Mid(strAWLZeile, 7, 6), "=     ", TextCompare: false) == 0)
									{
										long num26 = num5;
										for (long num9 = 1L; num9 <= num26; num9++)
										{
											if (Operators.CompareString(arrstrSKInfoZ[141, (int)num9], text3, TextCompare: false) == 0)
											{
												text4 = "sequence-no. " + Conversions.ToString(intSKNr) + " step " + Conversions.ToString(arrlngSKInfo[intSKNr, 269]) + " multiple assignment from " + text3;
												flag = true;
												break;
											}
										}
									}
								}
							}
							if (Operators.CompareString(text4, "", TextCompare: false) != 0)
							{
								string value;
								if (intLetzteSKNr != intSKNr)
								{
									intLetzteSKNr = intSKNr;
									value = "-----------------------------------------------------";
									ErrorZielDatei.WriteLine(value);
								}
								value = text4;
								ErrorZielDatei.WriteLine(value);
								text4 = "";
							}
							text = Conversions.ToString(500);
							if ((Operators.CompareString(arrstrSKInfo[intSKNr, 269], "SK", TextCompare: false) == 0) & (arrlngSKInfo[intSKNr, 269] == 0) & flag3)
							{
								bool flag = false;
								num5 = Conversions.ToLong(arrstrSKInfoZ[141, 0]);
								if (Operators.CompareString(Strings.Mid(strAWLZeile, 7, 6), "=     ", TextCompare: false) == 0)
								{
									long num27 = num5;
									for (long num9 = 1L; num9 <= num27; num9++)
									{
										if (Operators.CompareString(arrstrSKInfoZ[141, (int)num9], text3, TextCompare: false) == 0)
										{
											text4 = "sequence-no. " + Conversions.ToString(intSKNr) + " permanent-step multiple assignment from " + text3;
											flag = true;
											break;
										}
									}
								}
								if (!flag)
								{
									arrstrSKInfoZ[141, 0] = Conversions.ToString(num5 + 1);
									long num23 = Information.UBound(arrstrSKInfo);
									long num24 = Information.UBound(arrstrSKInfo, 2);
									long num25 = Information.UBound(arrstrSKInfoZ);
									if ((Information.UBound(arrstrSKInfo, 2) < num5 + 2) | (Information.UBound(arrstrSKInfoZ, 2) < num5 + 2))
									{
										arrstrSKInfo = (string[,])Utils.CopyArray(arrstrSKInfo, new string[(int)num23 + 1, (int)(num24 + 5000) + 1]);
										arrstrSKInfoZ = (string[,])Utils.CopyArray(arrstrSKInfoZ, new string[(int)num25 + 1, (int)(num24 + 5000) + 1]);
									}
									text = Conversions.ToString(550);
									arrstrSKInfoZ[141, (int)(num5 + 1)] = text3;
								}
							}
							if (Operators.CompareString(text4, "", TextCompare: false) != 0)
							{
								string value;
								if (intLetzteSKNr != intSKNr)
								{
									intLetzteSKNr = intSKNr;
									value = "-----------------------------------------------------";
									ErrorZielDatei.WriteLine(value);
								}
								value = text4;
								ErrorZielDatei.WriteLine(value);
								text4 = "";
							}
						}
						text = Conversions.ToString(600);
						if (flag2 | (arrlngSKInfo[intSKNr, 269] == 0))
						{
							long num16 = Conversions.ToLong(arrstrFBInfo[intSKNr, 0]) + 1;
							long num17 = num16;
							arrlngSKInfo[intSKNr + 400, (int)arrlngSKInfo[intSKNr, 269]] = num16;
							long num28 = ((arrlngSKInfo[intSKNr, 266] <= 0) ? arrlngSKInfo[intSKNr, (int)arrlngSKInfo[intSKNr, 269]] : (arrlngSKInfo[intSKNr, 266] + 1));
							string text5 = Conversions.ToString(intFBNr);
							num17++;
							num5 = Information.UBound(arrstrFBInfo, 2);
							if (Information.UBound(arrstrFBInfo, 2) <= num17 + 2)
							{
								arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num2 + 1, (int)(num5 + 10000) + 1]);
								arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num + 1, (int)(num5 + 10000) + 1]);
								arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num2 + 1, (int)(num5 + 10000) + 1]);
								arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num + 1, (int)(num5 + 10000) + 1]);
							}
							if (arrlngSKInfo[intSKNr, 258] == 0L)
							{
								arrstrFBInfo[intSKNr, (int)num17] = arrstrSKInfo[intSKNr, 273];
							}
							else
							{
								arrstrFBInfo[intSKNr, (int)num17] = arrstrSKInfo[intSKNr, 275];
							}
							num17++;
							num5 = Information.UBound(arrstrFBInfo, 2);
							if (Information.UBound(arrstrFBInfo, 2) <= num17 + 2)
							{
								arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num2 + 1, (int)(num5 + 10000) + 1]);
								arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num + 1, (int)(num5 + 10000) + 1]);
								arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num2 + 1, (int)(num5 + 10000) + 1]);
								arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num + 1, (int)(num5 + 10000) + 1]);
							}
							arrstrFBInfo[intSKNr, (int)num17] = arrstrSKInfo[intSKNr, 276];
							long num29 = ((arrlngSKInfo[intSKNr, 269] <= 0) ? arrlngSKInfo[intSKNr, 270] : arrlngSKInfo[intSKNr, 272]);
							long num30 = num29;
							for (long num9 = num28; num9 <= num30; num9++)
							{
								bool flag4 = true;
								string text2 = arrstrFB[intSKNr, (int)num9];
								if (Operators.CompareString(text2, "NETWORK; ", TextCompare: false) == 0)
								{
									flag4 = false;
								}
								if (Strings.Len(text2) > 5 && Operators.CompareString(Strings.Left(text2, 5), "TITLE", TextCompare: false) == 0)
								{
									flag4 = false;
								}
								if (Operators.CompareString(Strings.Left(text2, 2), "//", TextCompare: false) == 0)
								{
									flag4 = false;
								}
								text = Conversions.ToString(700);
								if (flag4)
								{
									num17++;
									num5 = Information.UBound(arrstrFBInfo, 2);
									if (Information.UBound(arrstrFBInfo, 2) <= num17 + 2)
									{
										arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num2 + 1, (int)(num5 + 10000) + 1]);
										arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num + 1, (int)(num5 + 10000) + 1]);
										arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num2 + 1, (int)(num5 + 10000) + 1]);
										arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num + 1, (int)(num5 + 10000) + 1]);
									}
									string text6 = arrstrFB[intSKNr, (int)num9];
									if (Strings.InStr(text6, arrstr_KeyWords[11] + "." + arrstr_KeyWords[5]) != 0)
									{
										num9 = num9;
									}
									if (arrlngSKInfo[intSKNr, 269] == 0L)
									{
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[4], "DB" + text5 + ".DBX   26.0");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[5], "DB" + text5 + ".DBX   26.1");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[13], "DB" + text5 + ".DBX   26.5");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[14], "DB" + text5 + ".DBX   26.2");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[15], "DB" + text5 + ".DBX   26.3");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[16], "DB" + text5 + ".DBX   26.6");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[17], "DB" + text5 + ".DBX   26.7");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[18], "DB" + text5 + ".DBX   26.4");
									}
									else
									{
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[4], "DB" + text5 + ".DBX   23.0");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[5], "DB" + text5 + ".DBX   23.1");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[6], "DB" + text5 + ".DBX   23.2");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[7], "DB" + text5 + ".DBX   23.3");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[13], "DB" + text5 + ".DBX   22.1");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[14], "DB" + text5 + ".DBX   22.2");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[15], "DB" + text5 + ".DBX   22.3");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[16], "DB" + text5 + ".DBX   22.6");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[17], "DB" + text5 + ".DBX   22.7");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[18], "DB" + text5 + ".DBX   23.4");
										text6 = Strings.Replace(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[21], "DB" + text5 + ".DBX   22.4");
									}
									arrstrFBInfo[intSKNr, (int)num17] = text6;
								}
							}
							arrstrFBInfo[intSKNr, (int)num16] = Conversions.ToString(num17);
							arrstrFBInfo[intSKNr, 0] = Conversions.ToString(num17);
						}
					}
					text = Conversions.ToString(800);
					if (((Operators.CompareString(Strings.Mid(strAWLZeile, 7, 6), "=     ", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(strAWLZeile, 7, 6), "S     ", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(strAWLZeile, 7, 6), "R     ", TextCompare: false) == 0)) & (Operators.CompareString(arrstrSKInfo[intSKNr, 269], "MK", TextCompare: false) == 0) & (Operators.CompareString(Strings.Left(strAWLZeile, 7), "TITLE =", TextCompare: false) != 0))
					{
						text = Conversions.ToString(801);
						string text3 = Strings.Mid(strAWLZeile, 13, Strings.InStr(strAWLZeile, ";") - 13);
						string text4 = "";
						bool flag = false;
						num5 = Conversions.ToLong(arrstrSKInfoZ[141, 0]);
						string text2 = "#" + arrstr_KeyWords[12];
						text = Conversions.ToString(802);
						if (Strings.Len(text3) > Strings.Len(text2) && Operators.CompareString(Strings.Left(text3, Strings.Len(text2)), text2, TextCompare: false) != 0)
						{
							if (Operators.CompareString(Strings.Mid(strAWLZeile, 7, 6), "=     ", TextCompare: false) == 0)
							{
								long num31 = num5;
								for (long num9 = 1L; num9 <= num31; num9++)
								{
									if (Operators.CompareString(arrstrSKInfoZ[141, (int)num9], text3, TextCompare: false) == 0)
									{
										text4 = "messageblock-no. " + Conversions.ToString(intSKNr) + " network " + arrstrSKInfoZ[142, 0] + " multiple assignment from " + text3;
										flag = true;
										break;
									}
								}
							}
							text = Conversions.ToString(803);
							if (!flag)
							{
								arrstrSKInfoZ[141, 0] = Conversions.ToString(num5 + 1);
								long num23 = Information.UBound(arrstrSKInfo);
								long num24 = Information.UBound(arrstrSKInfo, 2);
								long num25 = Information.UBound(arrstrSKInfoZ);
								if ((Information.UBound(arrstrSKInfo, 2) < num5 + 2) | (Information.UBound(arrstrSKInfoZ, 2) < num5 + 2))
								{
									arrstrSKInfo = (string[,])Utils.CopyArray(arrstrSKInfo, new string[(int)num23 + 1, (int)(num24 + 5000) + 1]);
									arrstrSKInfoZ = (string[,])Utils.CopyArray(arrstrSKInfoZ, new string[(int)num25 + 1, (int)(num24 + 5000) + 1]);
								}
								text = Conversions.ToString(850);
								arrstrSKInfoZ[141, (int)(num5 + 1)] = text3;
							}
						}
						if (Operators.CompareString(text4, "", TextCompare: false) != 0)
						{
							string value;
							if (intLetzteSKNr != intSKNr)
							{
								intLetzteSKNr = intSKNr;
								value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
							}
							value = text4;
							ErrorZielDatei.WriteLine(value);
							text4 = "";
						}
					}
					strLetzteAWLZeile = strAWLZeile;
					intLetzterSchritt = (int)arrlngSKInfo[intSKNr, 269];
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string value = "-----------------------------------------------------";
				ErrorZielDatei.WriteLine(value);
				value = "Abort: generating STL-Code FB" + Conversions.ToString(1000 + intSKNr) + " network " + arrstrSKInfoZ[142, 0] + " not possible (DiagGen #1213," + text + ")";
				ErrorZielDatei.WriteLine(value);
				MessageBox.Show("Error 401: " + value);
				result = false;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private string GetXMLInfoNS(ref XmlNamespaceManager ns, ref XmlNode node1, string sFirstChild, string sChildElement, string sAttribut, int Idx)
	{
		string result;
		try
		{
			XmlNode xmlNode = ((Operators.CompareString(sFirstChild, "", TextCompare: false) <= 0) ? node1 : node1.SelectSingleNode(sFirstChild, ns));
			XmlNodeList xmlNodeList = xmlNode.SelectNodes(sChildElement, ns);
			result = Idx switch
			{
				-1 => xmlNodeList[0].InnerText, 
				0 => Conversions.ToString(xmlNodeList.Count), 
				_ => xmlNodeList[checked(Idx - 1)].Attributes.GetNamedItem(sAttribut).Value, 
			};
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Idx == 0)
			{
				result = "0";
				ProjectData.ClearProjectError();
			}
			else
			{
				result = "";
				ProjectData.ClearProjectError();
			}
		}
		return result;
	}

	private string GetXMLInfo(ref XmlNode node, string sChildElement, string sAttribut, int Idx)
	{
		string result;
		try
		{
			XmlNodeList xmlNodeList = node.SelectNodes(sChildElement);
			result = Idx switch
			{
				-1 => xmlNodeList[0].InnerText, 
				0 => Conversions.ToString(xmlNodeList.Count), 
				_ => xmlNodeList[checked(Idx - 1)].Attributes.GetNamedItem(sAttribut).Value, 
			};
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Idx == 0)
			{
				result = Conversions.ToString(0);
				ProjectData.ClearProjectError();
			}
			else
			{
				result = "";
				ProjectData.ClearProjectError();
			}
		}
		return result;
	}

	private string GetMultilingualText(ref XmlNamespaceManager ns, ref XmlNode node)
	{
		checked
		{
			string result;
			try
			{
				XmlNodeList xmlNodeList = node.SelectNodes("MultilingualText/ObjectList/MultilingualTextItem/AttributeList", ns);
				intMultilinTxt_Count = xmlNodeList.Count;
				arrstrMultilinTxt_Sprache = new string[(int)intMultilinTxt_Count + 1];
				arrstrMultilinTxt_Text = new string[(int)intMultilinTxt_Count + 1];
				_ = "PlnEng: " + MySettingsProperty.Settings.PlnEng + " PlnGer: " + MySettingsProperty.Settings.PlnGer + " PlnOth: " + MySettingsProperty.Settings.PlnOth + " MneGer: " + MySettingsProperty.Settings.MneGer + " MneInt: " + MySettingsProperty.Settings.MneInt;
				int num = (int)(intMultilinTxt_Count - 1);
				for (int i = 0; i <= num; i++)
				{
					XmlNode node2 = xmlNodeList[i];
					arrstrMultilinTxt_Sprache[i + 1] = GetXMLInfo(ref node2, "Culture", "", -1);
					arrstrMultilinTxt_Text[i + 1] = GetXMLInfo(ref node2, "Text", "", -1);
				}
				string right;
				if (MySettingsProperty.Settings.PlnEng)
				{
					right = "en-US";
				}
				else if (MySettingsProperty.Settings.PlnGer)
				{
					right = "de-DE";
				}
				else if (MySettingsProperty.Settings.PlnSpa)
				{
					right = "es-ES";
				}
				else if (MySettingsProperty.Settings.PlnFre)
				{
					right = "fr-FR";
				}
				else if (MySettingsProperty.Settings.PlnFle)
				{
					right = "nl-BE";
				}
				else if (MySettingsProperty.Settings.PlnIta)
				{
					right = "it-IT";
				}
				else if (MySettingsProperty.Settings.PlnPor)
				{
					right = "pt-PT";
				}
				else if (MySettingsProperty.Settings.PlnOth)
				{
					right = "pl-PL";
				}
				else if (MySettingsProperty.Settings.PlnTur)
				{
					right = "tr-TR";
				}
				else
				{
					right = ((!MySettingsProperty.Settings.PlnBul) ? "" : "bg-BG");
				}
				string text = "";
				int num2 = (int)intMultilinTxt_Count;
				for (int i = 1; i <= num2; i++)
				{
					if (Operators.CompareString(arrstrMultilinTxt_Sprache[i], right, TextCompare: false) == 0)
					{
						text = arrstrMultilinTxt_Text[i];
						break;
					}
				}
				result = text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = "";
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private string GetMultilingualNetworkTitle(ref XmlNamespaceManager ns, ref XmlNode node, string Typ)
	{
		checked
		{
			string result;
			try
			{
				string text = "";
				XmlNodeList xmlNodeList = node.SelectNodes("MultilingualText", ns);
				int num = xmlNodeList.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					string value = xmlNodeList[i].Attributes.GetNamedItem("CompositionName").Value;
					_ = xmlNodeList[i].Attributes.GetNamedItem("ID").Value;
					if (Operators.CompareString(value, Typ, TextCompare: false) != 0)
					{
						continue;
					}
					XmlNodeList xmlNodeList2 = xmlNodeList[i].SelectNodes("ObjectList/MultilingualTextItem/AttributeList", ns);
					intMultilinTxt_Count = xmlNodeList2.Count;
					arrstrMultilinTxt_Sprache = new string[(int)intMultilinTxt_Count + 1];
					arrstrMultilinTxt_Text = new string[(int)intMultilinTxt_Count + 1];
					_ = "PlnEng: " + MySettingsProperty.Settings.PlnEng + " PlnGer: " + MySettingsProperty.Settings.PlnGer + " PlnOth: " + MySettingsProperty.Settings.PlnOth + " MneGer: " + MySettingsProperty.Settings.MneGer + " MneInt: " + MySettingsProperty.Settings.MneInt;
					int num2 = (int)(intMultilinTxt_Count - 1);
					for (int j = 0; j <= num2; j++)
					{
						XmlNode node2 = xmlNodeList2[j];
						arrstrMultilinTxt_Sprache[j + 1] = GetXMLInfo(ref node2, "Culture", "", -1);
						arrstrMultilinTxt_Text[j + 1] = GetXMLInfo(ref node2, "Text", "", -1);
					}
					string right;
					if (MySettingsProperty.Settings.PlnEng)
					{
						right = "en-US";
					}
					else if (MySettingsProperty.Settings.PlnGer)
					{
						right = "de-DE";
					}
					else if (MySettingsProperty.Settings.PlnSpa)
					{
						right = "es-ES";
					}
					else if (MySettingsProperty.Settings.PlnFre)
					{
						right = "fr-FR";
					}
					else if (MySettingsProperty.Settings.PlnFle)
					{
						right = "nl-BE";
					}
					else if (MySettingsProperty.Settings.PlnIta)
					{
						right = "it-IT";
					}
					else if (MySettingsProperty.Settings.PlnPor)
					{
						right = "pt-PT";
					}
					else if (MySettingsProperty.Settings.PlnOth)
					{
						right = "pl-PL";
					}
					else if (MySettingsProperty.Settings.PlnTur)
					{
						right = "tr-TR";
					}
					else
					{
						right = ((!MySettingsProperty.Settings.PlnBul) ? "" : "bg-BG");
					}
					int num3 = (int)intMultilinTxt_Count;
					for (int k = 1; k <= num3; k++)
					{
						if (Operators.CompareString(arrstrMultilinTxt_Sprache[k], right, TextCompare: false) == 0)
						{
							text = arrstrMultilinTxt_Text[k];
							break;
						}
					}
				}
				result = text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = "";
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private string GetMultilingualTextSDF(ref XmlNamespaceManager ns, ref XmlNode node, ref string[] arrstr_Comment)
	{
		checked
		{
			string result;
			try
			{
				XmlNodeList xmlNodeList = node.SelectNodes("MultilingualText/ObjectList/MultilingualTextItem/AttributeList", ns);
				intMultilinTxt_Count = xmlNodeList.Count;
				arrstrMultilinTxt_Sprache = new string[(int)intMultilinTxt_Count + 1];
				arrstrMultilinTxt_Text = new string[(int)intMultilinTxt_Count + 1];
				string text = "";
				_ = "PlnEng: " + MySettingsProperty.Settings.PlnEng + " PlnGer: " + MySettingsProperty.Settings.PlnGer + " PlnOth: " + MySettingsProperty.Settings.PlnOth + " MneGer: " + MySettingsProperty.Settings.MneGer + " MneInt: " + MySettingsProperty.Settings.MneInt;
				int num = (int)(intMultilinTxt_Count - 1);
				for (int i = 0; i <= num; i++)
				{
					XmlNode node2 = xmlNodeList[i];
					arrstrMultilinTxt_Sprache[i + 1] = GetXMLInfo(ref node2, "Culture", "", -1);
					arrstrMultilinTxt_Text[i + 1] = GetXMLInfo(ref node2, "Text", "", -1);
					arrstrMultilinTxt_Text[i + 1] = Strings.Replace(arrstrMultilinTxt_Text[i + 1], "\r\n", " ");
					if (Operators.CompareString(arrstrMultilinTxt_Sprache[i + 1], "en-US", TextCompare: false) == 0)
					{
						arrstr_Comment[10] = arrstrMultilinTxt_Text[i + 1];
					}
					if (Operators.CompareString(arrstrMultilinTxt_Sprache[i + 1], "de-DE", TextCompare: false) == 0)
					{
						arrstr_Comment[11] = arrstrMultilinTxt_Text[i + 1];
					}
					if (Operators.CompareString(arrstrMultilinTxt_Sprache[i + 1], "pt-PT", TextCompare: false) == 0)
					{
						arrstr_Comment[12] = arrstrMultilinTxt_Text[i + 1];
					}
					if (Operators.CompareString(arrstrMultilinTxt_Sprache[i + 1], "es-ES", TextCompare: false) == 0)
					{
						arrstr_Comment[13] = arrstrMultilinTxt_Text[i + 1];
					}
					if (Operators.CompareString(arrstrMultilinTxt_Sprache[i + 1], "it-IT", TextCompare: false) == 0)
					{
						arrstr_Comment[14] = arrstrMultilinTxt_Text[i + 1];
					}
					if (Operators.CompareString(arrstrMultilinTxt_Sprache[i + 1], "nl-BE", TextCompare: false) == 0)
					{
						arrstr_Comment[15] = arrstrMultilinTxt_Text[i + 1];
					}
					if (Operators.CompareString(arrstrMultilinTxt_Sprache[i + 1], "fr-FR", TextCompare: false) == 0)
					{
						arrstr_Comment[16] = arrstrMultilinTxt_Text[i + 1];
					}
					if (Operators.CompareString(arrstrMultilinTxt_Sprache[i + 1], "bg-BG", TextCompare: false) == 0)
					{
						arrstr_Comment[17] = arrstrMultilinTxt_Text[i + 1];
					}
					if (Operators.CompareString(arrstrMultilinTxt_Sprache[i + 1], "tr-TR", TextCompare: false) == 0)
					{
						arrstr_Comment[18] = arrstrMultilinTxt_Text[i + 1];
					}
					if (Operators.CompareString(arrstrMultilinTxt_Sprache[i + 1], "pl-PL", TextCompare: false) == 0)
					{
						arrstr_Comment[19] = arrstrMultilinTxt_Text[i + 1];
					}
				}
				string right;
				if (MySettingsProperty.Settings.PlnEng)
				{
					right = "en-US";
				}
				else if (MySettingsProperty.Settings.PlnGer)
				{
					right = "de-DE";
				}
				else if (MySettingsProperty.Settings.PlnSpa)
				{
					right = "es-ES";
				}
				else if (MySettingsProperty.Settings.PlnFre)
				{
					right = "fr-FR";
				}
				else if (MySettingsProperty.Settings.PlnFle)
				{
					right = "nl-BE";
				}
				else if (MySettingsProperty.Settings.PlnIta)
				{
					right = "it-IT";
				}
				else if (MySettingsProperty.Settings.PlnPor)
				{
					right = "pt-PT";
				}
				else if (MySettingsProperty.Settings.PlnOth)
				{
					right = "pl-PL";
				}
				else if (MySettingsProperty.Settings.PlnTur)
				{
					right = "tr-TR";
				}
				else
				{
					right = ((!MySettingsProperty.Settings.PlnBul) ? "" : "bg-BG");
				}
				int num2 = (int)intMultilinTxt_Count;
				for (int i = 1; i <= num2; i++)
				{
					if (Operators.CompareString(arrstrMultilinTxt_Sprache[i], right, TextCompare: false) == 0)
					{
						text = arrstrMultilinTxt_Text[i];
						break;
					}
				}
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					int num3 = (int)intMultilinTxt_Count;
					for (int i = 1; i <= num3; i++)
					{
						if (Operators.CompareString(arrstrMultilinTxt_Sprache[i], "en-US", TextCompare: false) == 0)
						{
							text = arrstrMultilinTxt_Text[i];
							break;
						}
					}
				}
				text = Strings.Replace(text, "\r\n", " ");
				result = text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = "";
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private string MnemonikAdresse(string strAdresseT1, bool MnemonkEnglish)
	{
		string expression = strAdresseT1;
		if (MnemonkEnglish)
		{
			expression = Strings.Replace(expression, "E", "I");
			expression = Strings.Replace(expression, "A", "Q");
			return Strings.Replace(expression, "Z", "C");
		}
		expression = Strings.Replace(expression, "I", "E");
		expression = Strings.Replace(expression, "Q", "A");
		return Strings.Replace(expression, "C", "Z");
	}

	private string MnemonikBefehl(string strBefehl, bool MnemonkEnglish)
	{
		string text = strBefehl;
		if (MnemonkEnglish)
		{
			switch (Strings.Len(text))
			{
			case 1:
				return Strings.Replace(text, "U", "A");
			case 2:
				text = Strings.Replace(text, "SA", "SF");
				text = Strings.Replace(text, "SE", "SD");
				text = Strings.Replace(text, "SI", "SP");
				text = Strings.Replace(text, "U(", "A(");
				text = Strings.Replace(text, "UD", "AD");
				text = Strings.Replace(text, "UN", "AN");
				text = Strings.Replace(text, "UW", "AW");
				text = Strings.Replace(text, "ZR", "CD");
				return Strings.Replace(text, "ZV", "CU");
			case 3:
				text = Strings.Replace(text, "AUF", "OPN");
				text = Strings.Replace(text, "BEA", "BEU");
				text = Strings.Replace(text, "BEB", "BEC");
				text = Strings.Replace(text, "SPA", "JU");
				text = Strings.Replace(text, "SPB", "JC");
				text = Strings.Replace(text, "SPL", "JL");
				text = Strings.Replace(text, "SPM", "JM");
				text = Strings.Replace(text, "SPN", "JN");
				text = Strings.Replace(text, "SPO", "JO");
				text = Strings.Replace(text, "SPP", "JP");
				text = Strings.Replace(text, "SPS", "JOS");
				text = Strings.Replace(text, "SPU", "JUO");
				text = Strings.Replace(text, "SPZ", "JZ");
				text = Strings.Replace(text, "TAD", "CAD");
				text = Strings.Replace(text, "TAR", "CAR");
				text = Strings.Replace(text, "TAW", "CAW");
				text = Strings.Replace(text, "TDB", "CDB");
				return Strings.Replace(text, "UN(", "AN(");
			case 4:
				text = Strings.Replace(text, "SPBB", "JCB");
				text = Strings.Replace(text, "SPBN", "JCN");
				text = Strings.Replace(text, "SPMZ", "JMZ");
				return Strings.Replace(text, "SPPZ", "JPZ");
			case 5:
				text = Strings.Replace(text, "SPBIN", "JNBI");
				return Strings.Replace(text, "SPBNB", "JNB");
			default:
				return text;
			}
		}
		switch (Strings.Len(text))
		{
		case 1:
			return Strings.Replace(text, "A", "U");
		case 2:
			text = Strings.Replace(text, "SF", "SA");
			text = Strings.Replace(text, "SD", "SE");
			text = Strings.Replace(text, "SP", "SI");
			text = Strings.Replace(text, "JU", "SPA");
			text = Strings.Replace(text, "JC", "SPB");
			text = Strings.Replace(text, "JL", "SPL");
			text = Strings.Replace(text, "JM", "SPM");
			text = Strings.Replace(text, "JN", "SPN");
			text = Strings.Replace(text, "JO", "SPO");
			text = Strings.Replace(text, "JP", "SPP");
			text = Strings.Replace(text, "JZ", "SPZ");
			text = Strings.Replace(text, "A(", "U(");
			text = Strings.Replace(text, "AD", "UD");
			return Strings.Replace(text, "AN", "UN");
		case 3:
			text = Strings.Replace(text, "OPN", "AUF");
			text = Strings.Replace(text, "BEU", "BEA");
			text = Strings.Replace(text, "BEC", "BEB");
			text = Strings.Replace(text, "JCB", "SPBB");
			text = Strings.Replace(text, "JCN", "SPBN");
			text = Strings.Replace(text, "JNB", "SPBNB");
			text = Strings.Replace(text, "JMZ", "SPMZ");
			text = Strings.Replace(text, "JPZ", "SPPZ");
			text = Strings.Replace(text, "JOS", "SPS");
			text = Strings.Replace(text, "JUO", "SPU");
			text = Strings.Replace(text, "CAD", "TAD");
			text = Strings.Replace(text, "CAR", "TAR");
			text = Strings.Replace(text, "CAW", "TAW");
			text = Strings.Replace(text, "CDB", "TDB");
			text = Strings.Replace(text, "AN(", "UN(");
			text = Strings.Replace(text, "AW", "UW");
			text = Strings.Replace(text, "CD", "ZR");
			return Strings.Replace(text, "CU", "ZV");
		case 4:
			return Strings.Replace(text, "JNBI", "SPBIN");
		default:
			return text;
		}
	}

	public string GetTagsCount(string strQuellXML)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string result;
		try
		{
			xmlDocument.Load(strQuellXML);
			new XmlNamespaceManager(xmlDocument.NameTable).AddNamespace("ns", "");
			intFBNr = 0L;
			result = Conversions.ToString((long)xmlDocument.DocumentElement.SelectNodes(".//SW.Tags.PlcTagTable/ObjectList/SW.Tags.PlcTag").Count);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = Conversions.ToString(Value: false);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string GetBausteinTypNr(ref StreamWriter SDFZielDatei, ref StreamWriter InfoZielDatei, string strQuellXML, ref string strType, ref string strNr, ref string strName, ref string[] arrstr_SymbolGesamtAbsolut, ref string[] arrstr_SymbolGesamtSymb, ref string[] arrstr_SymbolGesamtSymbKommentar, ref long lngAnzahlSymbolGesamt, ref string[,] arrstr_SymbolBlock, ref string[] arrstr_Sprachkennungen)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		string[] array = new string[20];
		XmlDocument xmlDocument = new XmlDocument();
		string result;
		checked
		{
			try
			{
				xmlDocument.Load(strQuellXML);
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("ns", "");
				xmlNamespaceManager.AddNamespace("nsIF", strAddNamespaceNsIF);
				XmlNodeList xmlNodeList = xmlDocument.DocumentElement.SelectNodes(".//SW.Blocks.GlobalDB/AttributeList");
				if (xmlNodeList.Count != 0)
				{
					text = "DB";
				}
				else
				{
					xmlNodeList = xmlDocument.DocumentElement.SelectNodes(".//SW.Blocks.OB/AttributeList");
					if (xmlNodeList.Count != 0)
					{
						text = "OB";
					}
					else
					{
						xmlNodeList = xmlDocument.DocumentElement.SelectNodes(".//SW.Blocks.FB/AttributeList");
						if (xmlNodeList.Count != 0)
						{
							text = "FB";
						}
						else
						{
							xmlNodeList = xmlDocument.DocumentElement.SelectNodes(".//SW.Blocks.FC/AttributeList");
							if (xmlNodeList.Count != 0)
							{
								text = "FC";
							}
							else
							{
								xmlNodeList = xmlDocument.DocumentElement.SelectNodes(".//SW.Blocks.InstanceDB/AttributeList");
								if (xmlNodeList.Count != 0)
								{
									text = "DB";
								}
								else
								{
									xmlNodeList = xmlDocument.DocumentElement.SelectNodes(".//SW.Blocks.ArrayDB/AttributeList");
									if (xmlNodeList.Count != 0)
									{
										text = "DB";
									}
									else
									{
										xmlNodeList = xmlDocument.DocumentElement.SelectNodes(".//SW.Types.PlcStruct/AttributeList");
										if (xmlNodeList.Count != 0)
										{
											text = "UDT";
										}
									}
								}
							}
						}
					}
				}
				if (Operators.CompareString(text, "", TextCompare: false) != 0)
				{
					XmlNode node = xmlNodeList[0];
					text2 = GetXMLInfo(ref node, "Number", "", -1);
					text3 = GetXMLInfo(ref node, "Name", "", -1);
				}
				strType = text;
				strNr = text2;
				strName = text3;
				if ((Operators.CompareString(strType, "FB", TextCompare: false) == 0) & (Conversion.Val(strNr) >= 1001.0) & (Conversion.Val(strNr) <= 1255.0))
				{
					arrstrSeqFBName[(int)Math.Round(Conversion.Val(strNr))] = strName;
				}
				if ((Operators.CompareString(strType, "DB", TextCompare: false) == 0) & (Conversion.Val(strNr) >= 1001.0) & (Conversion.Val(strNr) <= 1255.0))
				{
					arrstrSeqDBName[(int)Math.Round(Conversion.Val(strNr))] = strName;
				}
				string strDataType = strType + Strings.Mid("                                                                                ", 1, 10 - Strings.Len(strType) - Strings.Len(strNr)) + strNr;
				if ((Operators.CompareString(text, "FB", TextCompare: false) == 0) | (Operators.CompareString(text, "DB", TextCompare: false) == 0) | (Operators.CompareString(text, "OB", TextCompare: false) == 0) | (Operators.CompareString(text, "FC", TextCompare: false) == 0))
				{
					MakeSDFLine(ref SDFZielDatei, ref InfoZielDatei, strName, "%" + strType + strNr, strDataType, "", 1, ref arrstr_SymbolGesamtAbsolut, ref arrstr_SymbolGesamtSymb, ref arrstr_SymbolGesamtSymbKommentar, ref lngAnzahlSymbolGesamt);
					array = new string[20];
					string strOperandAbs = strType + strNr;
					string strOperandSym = strName;
					AddArrSymbolic(strOperandAbs, strOperandSym, strType, ref array, ref arrstr_SymbolBlock);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = "";
				ProjectData.ClearProjectError();
				goto IL_033c;
			}
			result = text + text2;
			goto IL_033c;
		}
		IL_033c:
		return result;
	}

	public string GetFBnr(ref StreamWriter ErrorZielDatei, string strQuellXML, ref string strUDT99xName, ref string strUDT99xDatatype, string strXMLNameUDT998alt, string strXMLNameUDT998neu, string strXMLNameUDT999alt, string strXMLNameUDT999neu)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string result;
		checked
		{
			bool flag;
			string xMLInfo;
			try
			{
				xmlDocument.Load(strQuellXML);
				XmlNamespaceManager ns = new XmlNamespaceManager(xmlDocument.NameTable);
				ns.AddNamespace("ns", "");
				ns.AddNamespace("nsIF", strAddNamespaceNsIF);
				string text = ".//nsIF";
				flag = false;
				XmlNode node = xmlDocument.DocumentElement.SelectNodes(".//SW.Blocks.FB/AttributeList")[0];
				xMLInfo = GetXMLInfo(ref node, "Number", "", -1);
				XmlNodeList xmlNodeList = node.SelectNodes("Interface", ns)[0].SelectNodes(text + ":Sections", ns);
				_ = xmlNodeList.Count;
				XmlNode node2 = xmlNodeList[0];
				XmlNodeList xmlNodeList2 = node2.SelectNodes(text + ":Section", ns);
				strUDT99xName = "";
				_ = xmlNodeList2.Count;
				int num = xmlNodeList2.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					XmlNode node3 = xmlNodeList2[i];
					if (Operators.CompareString(GetXMLInfoNS(ref ns, ref node2, "", text + ":Section", "Name", i + 1), "Static", TextCompare: false) != 0)
					{
						continue;
					}
					int num2 = Conversions.ToInteger(GetXMLInfoNS(ref ns, ref node3, "", text + ":Member", "", 0));
					for (int j = 1; j <= num2; j++)
					{
						string xMLInfoNS = GetXMLInfoNS(ref ns, ref node3, "", text + ":Member", "Name", j);
						string xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node3, "", text + ":Member", "Datatype", j);
						if ((Operators.CompareString(xMLInfoNS2, "\"" + strXMLNameUDT998alt + "\"", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS2, "\"" + strXMLNameUDT998neu + "\"", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS2, "\"" + strXMLNameUDT999alt + "\"", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS2, "\"" + strXMLNameUDT999neu + "\"", TextCompare: false) == 0))
						{
							flag = true;
							strUDT99xName = xMLInfoNS;
							strUDT99xDatatype = xMLInfoNS2;
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = "";
				ProjectData.ClearProjectError();
				goto IL_0335;
			}
			if (flag)
			{
				result = xMLInfo;
			}
			else
			{
				bool flag2;
				if (Operators.CompareString(xMLInfo, "", TextCompare: false) != 0)
				{
					flag2 = true;
					long num3 = 0L;
					if (Strings.Len(xMLInfo) == 4)
					{
						int j = 1;
						do
						{
							string left = Strings.Mid(xMLInfo, j, 1);
							if (Operators.CompareString(left, Conversions.ToString(0), TextCompare: false) < 0 || Operators.CompareString(left, Conversions.ToString(9), TextCompare: false) > 0)
							{
								flag2 = false;
							}
							j++;
						}
						while (j <= 4);
						if (flag2)
						{
							num3 = Conversions.ToInteger(xMLInfo);
							flag2 = (((num3 >= 1001) & (num3 <= 1255)) ? true : false);
						}
					}
					else
					{
						flag2 = false;
					}
				}
				else
				{
					flag2 = false;
				}
				if (flag2 & !flag)
				{
					string value = "-----------------------------------------------------";
					ErrorZielDatei.WriteLine(value);
					value = "functionblock " + xMLInfo + " declaration static datatype sequence- or messageblock missing (DiagGen #101)";
					ErrorZielDatei.WriteLine(value);
				}
				result = "";
			}
			goto IL_0335;
		}
		IL_0335:
		return result;
	}

	public string GetSymbol(ref XmlDocument Ourxml, ref XmlNamespaceManager OurNSmgr, ref XmlNode NodeAC, string strNS, ref string strSymbolScope, ref string strSymbol, ref string strSymbolAbsolut)
	{
		strSymbolScope = "";
		strSymbol = "";
		strSymbolAbsolut = "";
		string text = "";
		strSymbol = "";
		strSymbolAbsolut = "";
		checked
		{
			string result;
			try
			{
				int num = NodeAC.Attributes.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (Operators.CompareString(NodeAC.Attributes[i].Name, "Scope", TextCompare: false) == 0)
					{
						text = NodeAC.Attributes[i].Value;
					}
				}
				string text3 = default;
				string text7 = default;
				if ((Operators.CompareString(text, "GlobalVariable", TextCompare: false) == 0) | (Operators.CompareString(text, "LocalVariable", TextCompare: false) == 0))
				{
					string xMLInfoNS = GetXMLInfoNS(ref OurNSmgr, ref NodeAC, "", strNS + ":Address", "BitOffset", 1);
					GetXMLInfoNS(ref OurNSmgr, ref NodeAC, "", strNS + ":Address", "BlockNumber", 1);
					GetXMLInfoNS(ref OurNSmgr, ref NodeAC, "", strNS + ":Address", "Area", 1);
					GetXMLInfoNS(ref OurNSmgr, ref NodeAC, "", strNS + ":ConstantType", "", 1);
					string xMLInfoNS2 = GetXMLInfoNS(ref OurNSmgr, ref NodeAC, "", strNS + ":ConstantValue", "", -1);
					if (Strings.InStr(xMLInfoNS2, "Dec_signed") != 0)
					{
						int num2 = Strings.InStr(xMLInfoNS2, "Dec_signed");
						xMLInfoNS2 = Strings.Left(xMLInfoNS2, num2 - 1);
					}
					int num3 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref NodeAC, strNS + ":Symbol", strNS + ":Component", "", 0));
					string[] array = new string[num3 + 1];
					string text2 = "";
					text3 = "";
					string text4 = "";
					if (num3 > 0)
					{
						XmlNode xmlNode = NodeAC.SelectNodes(strNS + ":Symbol", OurNSmgr)[0];
						int num4 = num3;
						for (int j = 1; j <= num4; j++)
						{
							XmlNode node = xmlNode.SelectNodes(strNS + ":Component", OurNSmgr)[j - 1];
							array[j] = GetXMLInfoNS(ref OurNSmgr, ref NodeAC, strNS + ":Symbol", strNS + ":Component", "Name", j);
							string xMLInfoNS3 = GetXMLInfoNS(ref OurNSmgr, ref node, "", strNS + ":Access", "Scope", 1);
							string xMLInfoNS4 = GetXMLInfoNS(ref OurNSmgr, ref node, "", strNS + ":Constant", "Name", 1);
							GetXMLInfoNS(ref OurNSmgr, ref node, strNS + ":Constant", strNS + ":ConstantType", "", -1);
							string xMLInfoNS5 = GetXMLInfoNS(ref OurNSmgr, ref node, strNS + ":Constant", strNS + ":ConstantValue", "", -1);
							string text5 = xMLInfoNS3 switch
							{
								"LiteralConstant" => "[" + xMLInfoNS5 + "]", 
								"GlobalConstant" => "[" + xMLInfoNS4 + "]", 
								"LocalConstant" => "[" + xMLInfoNS5 + "]", 
								_ => "", 
							};
							if (j > 1)
							{
								if (Operators.CompareString(text, "GlobalVariable", TextCompare: false) == 0)
								{
									text2 = ((j != 2) ? (text2 + "." + array[j] + text5) : ("\"" + text2 + "\"." + array[j] + text5));
									text3 = text3 + "." + array[j] + text5;
								}
								else
								{
									text2 = text2 + "." + array[j] + text5;
									text3 = text2;
								}
							}
							else
							{
								text2 = array[j] + text5;
								text3 = text2;
							}
							switch (j)
							{
							case 1:
								_ = array[j] + text5;
								break;
							case 2:
								text4 = array[j] + text5;
								break;
							default:
								text4 = text4 + "." + array[j] + text5;
								break;
							}
						}
					}
					string text6 = GetXMLInfoNS(ref OurNSmgr, ref NodeAC, strNS + ":Symbol", strNS + ":Address", "Informative", 1);
					string xMLInfoNS6 = GetXMLInfoNS(ref OurNSmgr, ref NodeAC, strNS + ":Symbol", strNS + ":Address", "BitOffset", 1);
					string xMLInfoNS7 = GetXMLInfoNS(ref OurNSmgr, ref NodeAC, strNS + ":Symbol", strNS + ":Address", "Type", 1);
					string xMLInfoNS8 = GetXMLInfoNS(ref OurNSmgr, ref NodeAC, strNS + ":Symbol", strNS + ":Address", "Area", 1);
					string xMLInfoNS9 = GetXMLInfoNS(ref OurNSmgr, ref NodeAC, strNS + ":Symbol", strNS + ":Address", "BlockNumber", 1);
					string adressAbsolut = GetAdressAbsolut(text3);
					text7 = ((Operators.CompareString(adressAbsolut, "", TextCompare: false) == 0) ? text2 : adressAbsolut);
					if (Operators.CompareString(text6, null, TextCompare: false) == 0)
					{
						text6 = Conversions.ToString(Value: false);
					}
					if (Conversions.ToBoolean(text6))
					{
						string text9;
						string text8;
						unchecked
						{
							text8 = Conversions.ToString(Conversions.ToInteger(xMLInfoNS) / 8);
							text9 = Conversions.ToString(Conversions.ToInteger(xMLInfoNS6) % 8);
						}
						switch (xMLInfoNS7)
						{
						case "Bool":
							switch (xMLInfoNS8)
							{
							case "Memory":
							{
								string strAdresse = "%M" + text8 + "." + text9;
								text7 = MakeAddress(strAdresse, 0);
								break;
							}
							case "Input":
							{
								string strAdresse = "%E" + text8 + "." + text9;
								text7 = MakeAddress(strAdresse, 0);
								break;
							}
							case "Output":
							{
								string strAdresse = "%A" + text8 + "." + text9;
								text7 = MakeAddress(strAdresse, 0);
								break;
							}
							case "Timer":
							{
								string strAdresse = "%T" + xMLInfoNS6;
								text7 = MakeAddress(strAdresse, 0);
								break;
							}
							case "Counter":
							{
								string strAdresse = "%C" + xMLInfoNS6;
								text7 = MakeAddress(strAdresse, 0);
								break;
							}
							case "DB":
								text8 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text8)) + text8;
								text7 = "DB" + xMLInfoNS9 + ".DBX" + text8 + "." + text9;
								break;
							}
							break;
						case "Timer":
							if (Operators.CompareString(xMLInfoNS8, "Timer", TextCompare: false) == 0)
							{
								string strAdresse = "%T" + xMLInfoNS6;
								text7 = MakeAddress(strAdresse, 0);
							}
							break;
						case "Counter":
							if (Operators.CompareString(xMLInfoNS8, "Counter", TextCompare: false) == 0)
							{
								string strAdresse = "%Z" + xMLInfoNS6;
								text7 = MakeAddress(strAdresse, 0);
							}
							break;
						case "Byte":
						case "Char":
						case "SInt":
						case "USInt":
							switch (xMLInfoNS8)
							{
							case "Memory":
							{
								string strAdresse = "%MB" + text8;
								text7 = MakeAddress(strAdresse, 0);
								break;
							}
							case "Input":
							{
								string strAdresse = "%EB" + text8;
								text7 = MakeAddress(strAdresse, 0);
								break;
							}
							case "Output":
							{
								string strAdresse = "%AB" + text8;
								text7 = MakeAddress(strAdresse, 0);
								break;
							}
							case "DB":
								text8 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text8)) + text8;
								text7 = "DB" + xMLInfoNS9 + ".DBB" + text8;
								break;
							}
							break;
						case "Word":
						case "Int":
						case "UInt":
						case "S5Time":
							switch (xMLInfoNS8)
							{
							case "Memory":
							{
								string strAdresse = "%MW" + text8;
								text7 = MakeAddress(strAdresse, 0);
								break;
							}
							case "Input":
							{
								string strAdresse = "%EW" + text8;
								text7 = MakeAddress(strAdresse, 0);
								break;
							}
							case "Output":
							{
								string strAdresse = "%AW" + text8;
								text7 = MakeAddress(strAdresse, 0);
								break;
							}
							case "DB":
								text8 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text8)) + text8;
								text7 = "DB" + xMLInfoNS9 + ".DBW" + text8;
								break;
							}
							break;
						case "DWord":
						case "DInt":
						case "UDInt":
						case "Real":
						case "Time":
							switch (xMLInfoNS8)
							{
							case "Memory":
							{
								string strAdresse = "%MD" + text8;
								text7 = MakeAddress(strAdresse, 0);
								break;
							}
							case "Input":
							{
								string strAdresse = "%ED" + text8;
								text7 = MakeAddress(strAdresse, 0);
								break;
							}
							case "Output":
							{
								string strAdresse = "%AD" + text8;
								text7 = MakeAddress(strAdresse, 0);
								break;
							}
							case "DB":
								text8 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text8)) + text8;
								text7 = "DB" + xMLInfoNS9 + ".DBD" + text8;
								break;
							}
							break;
						}
					}
				}
				GetXMLInfoNS(ref OurNSmgr, ref NodeAC, strNS + ":LineComment", strNS + ":Text", "", -1);
				strSymbolScope = text;
				strSymbol = text3;
				strSymbolAbsolut = text7;
				result = text7;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = "";
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public string Tags_XML2SDF(ref StreamWriter SDFZielDatei, ref StreamWriter InfoZielDatei, ref ReadOnlyCollection<string> Filelist, ref string[] arg_arrstrFileList_UDTName, ref string[] arg_arrstrFileList_UDT, string strQuellXML, string strFkt, ref string[] arg_arrstr_KeyWords, ref string[] arrstr_SymbolGesamtAbsolut, ref string[] arrstr_SymbolGesamtSymb, ref string[] arrstr_SymbolGesamtSymbKommentar, ref long lngAnzahlSymbolGesamt, ref string[,] arrstr_SymbolE, ref string[,] arrstr_SymbolA, ref string[,] arrstr_SymbolM, ref string[,] arrstr_SymbolT, ref string[,] arrstr_SymbolZ, ref string[,] arrstr_SymbolDB, ref string[,] arrstr_SymbolBlock, ref string[] arrstr_Sprachkennungen)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlDocument xmlDocument2 = new XmlDocument();
		string text = null;
		string[] arrstr_Comment = new string[20];
		string[] array = new string[20];
		blnDetailausgabe = GUI.cbExtOutput.Checked;
		blnStatusausgabe = GUI.cbExtOutput.Checked;
		string text2 = "";
		string text3 = "";
		long num = 0L;
		string result;
		checked
		{
			try
			{
				if (MySettingsProperty.Settings.PlnEng)
				{
					strAkutelleMultiLanguage = "en-US";
				}
				else if (MySettingsProperty.Settings.PlnGer)
				{
					strAkutelleMultiLanguage = "de-DE";
				}
				else if (MySettingsProperty.Settings.PlnSpa)
				{
					strAkutelleMultiLanguage = "es-ES";
				}
				else if (MySettingsProperty.Settings.PlnFre)
				{
					strAkutelleMultiLanguage = "fr-FR";
				}
				else if (MySettingsProperty.Settings.PlnFle)
				{
					strAkutelleMultiLanguage = "nl-BE";
				}
				else if (MySettingsProperty.Settings.PlnIta)
				{
					strAkutelleMultiLanguage = "it-IT";
				}
				else if (MySettingsProperty.Settings.PlnPor)
				{
					strAkutelleMultiLanguage = "pt-PT";
				}
				else if (MySettingsProperty.Settings.PlnOth)
				{
					strAkutelleMultiLanguage = "pl-PL";
				}
				else if (MySettingsProperty.Settings.PlnTur)
				{
					strAkutelleMultiLanguage = "tr-TR";
				}
				else if (MySettingsProperty.Settings.PlnBul)
				{
					strAkutelleMultiLanguage = "bg-BG";
				}
				else
				{
					strAkutelleMultiLanguage = "en-US";
				}
				xmlDocument.Load(strQuellXML);
				num = 1L;
				XmlNamespaceManager ns = new XmlNamespaceManager(xmlDocument.NameTable);
				ns.AddNamespace("ns", "");
				num = 2L;
				intFBNr = 0L;
				XmlNodeList xmlNodeList = xmlDocument.DocumentElement.SelectNodes(".//SW.Tags.PlcTagTable/ObjectList/SW.Tags.PlcTag");
				string text4 = "";
				for (int i = Strings.Len(strQuellXML); i >= 1 && Operators.CompareString(Strings.Mid(strQuellXML, i, 1), "\\", TextCompare: false) != 0; i += -1)
				{
					text4 = Strings.Mid(strQuellXML, i, 1) + text4;
				}
				string text5 = "PLC tags ..\\" + text4 + " number of tags = " + Conversions.ToString(xmlNodeList.Count);
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text5, Clear: false);
				}
				InfoZielDatei.WriteLine(text5);
				num = 3L;
				long num2 = xmlNodeList.Count;
				long num3 = default;
				switch (strFkt)
				{
				case "New":
				case "New1":
					num3 = 1L;
					lngAnzahlTags = num2;
					lngAnzahlTags = num2 + 2;
					arrTags_strSymbol = new string[(int)lngAnzahlTags + 1];
					arrTags_strAddress = new string[(int)lngAnzahlTags + 1];
					arrTags_strAddressSDF = new string[(int)lngAnzahlTags + 1];
					arrTags_strAddressAWL = new string[(int)lngAnzahlTags + 1];
					arrTags_strDataType = new string[(int)lngAnzahlTags + 1];
					arrTags_strComment = new string[(int)lngAnzahlTags + 1];
					break;
				case "Add":
				{
					num3 = lngAnzahlTags + 1;
					lngAnzahlTags += num2;
					ref string[] reference = ref arrTags_strSymbol;
					reference = (string[])Utils.CopyArray(reference, new string[(int)lngAnzahlTags + 1]);
					ref string[] reference2 = ref arrTags_strAddress;
					reference2 = (string[])Utils.CopyArray(reference2, new string[(int)lngAnzahlTags + 1]);
					ref string[] reference3 = ref arrTags_strAddressSDF;
					reference3 = (string[])Utils.CopyArray(reference3, new string[(int)lngAnzahlTags + 1]);
					ref string[] reference4 = ref arrTags_strAddressAWL;
					reference4 = (string[])Utils.CopyArray(reference4, new string[(int)lngAnzahlTags + 1]);
					ref string[] reference5 = ref arrTags_strDataType;
					reference5 = (string[])Utils.CopyArray(reference5, new string[(int)lngAnzahlTags + 1]);
					ref string[] reference6 = ref arrTags_strComment;
					reference6 = (string[])Utils.CopyArray(reference6, new string[(int)lngAnzahlTags + 1]);
					break;
				}
				}
				num = 4L;
				string text6 = ".//ns";
				long num4 = 0L;
				long num5 = num2 - 1;
				long num6;
				long num10 = default;
				bool flag4 = default;
				int num28 = default;
				long num29 = default;
				string text15 = default;
				for (num6 = 0L; num6 <= num5; num6++)
				{
					XmlNode node = xmlNodeList[(int)num6];
					string text7 = GetXMLInfoNS(ref ns, ref node, text6 + ":AttributeList", text6 + ":LogicalAddress", "", -1);
					string xMLInfoNS = GetXMLInfoNS(ref ns, ref node, text6 + ":AttributeList", text6 + ":Name", "", -1);
					node.SelectSingleNode("LinkList");
					string xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node, text6 + ":AttributeList", text6 + ":DataTypeName", "", -1);
					XmlNode node2 = node.SelectSingleNode("ObjectList");
					string multilingualTextSDF = GetMultilingualTextSDF(ref ns, ref node2, ref arrstr_Comment);
					num = 5L;
					bool flag = false;
					bool flag2 = false;
					string xMLInfo;
					if ((Operators.CompareString(xMLInfoNS2, "", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "Bool", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "Byte", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "Word", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "DWord", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "LWord", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "SInt", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "Int", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "DInt", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "USInt", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "UInt", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "UDInt", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "LInt", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "ULInt", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "Real", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "LReal", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "S5Time", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "Time", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "LTime", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "Char", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "WChar", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "Timer", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS2, "Counter", TextCompare: false) != 0))
					{
						long num7 = Conversions.ToInteger(arg_arrstrFileList_UDTName[0]);
						string text8 = Strings.Mid(xMLInfoNS2, 2, Strings.Len(xMLInfoNS2) - 2);
						flag2 = false;
						long num8 = num7;
						long num9;
						for (num9 = 1L; num9 <= num8; num9++)
						{
							if (Operators.CompareString(arg_arrstrFileList_UDTName[(int)num9], text8, TextCompare: false) == 0)
							{
								flag2 = true;
								break;
							}
						}
						if (flag2)
						{
							text2 = text8;
							intFBNr = num10;
							num = 10L;
							if (CheckLoadXMLFile(ref arg_arrstrFileList_UDT[(int)num9], ref InfoZielDatei))
							{
								xmlDocument2.Load(arg_arrstrFileList_UDT[(int)num9]);
								num = 11L;
								XmlNamespaceManager ns2 = new XmlNamespaceManager(xmlDocument2.NameTable);
								ns2.AddNamespace("ns", "");
								ns2.AddNamespace("nsAWL", strAddNamespaceNsAWL);
								ns2.AddNamespace("nsKOP", strAddNamespaceNsKOP);
								ns2.AddNamespace("nsIF", strAddNamespaceNsIF);
								num = 12L;
								intFBNr = num9;
								XmlNode node3 = xmlDocument2.DocumentElement.SelectNodes(".//SW.Types.PlcStruct/AttributeList")[0];
								num = 13L;
								xMLInfo = GetXMLInfo(ref node3, "Name", "", -1);
								num = 14L;
								text = ((Strings.Len(xMLInfoNS2) <= 2) ? "-" : Strings.Mid(xMLInfoNS2, 2, Strings.Len(xMLInfoNS2) - 2));
								num = 15L;
								if (Operators.CompareString(text, xMLInfo, TextCompare: false) == 0)
								{
									num = 16L;
									xMLInfo = text7;
									string text9 = "";
									string text10 = "";
									long num11 = Strings.Len(text7);
									for (long num12 = 1L; num12 <= num11; num12++)
									{
										string left = Strings.Mid(text7, (int)num12, 1);
										if (Operators.CompareString(left, Conversions.ToString(0), TextCompare: false) >= 0 && Operators.CompareString(left, Conversions.ToString(9), TextCompare: false) <= 0)
										{
											text9 += Strings.Mid(text7, (int)num12, 1);
											continue;
										}
										if (Operators.CompareString(text9, "", TextCompare: false) != 0)
										{
											break;
										}
										text10 += Strings.Mid(text7, (int)num12, 1);
									}
									long num13 = (long)Math.Round(Conversion.Val(text9));
									long num14 = num13;
									long num15 = num13;
									string text11 = "";
									long num16 = -1L;
									num = 14L;
									string text12 = ".//nsIF";
									XmlNodeList xmlNodeList2 = node3.SelectNodes("Interface", ns2)[0].SelectNodes(text12 + ":Sections", ns2);
									_ = xmlNodeList2.Count;
									XmlNode node4 = xmlNodeList2[0];
									XmlNodeList xmlNodeList3 = node4.SelectNodes(text12 + ":Section", ns2);
									_ = xmlNodeList3.Count;
									num = 15L;
									int num17 = xmlNodeList3.Count - 1;
									for (int j = 0; j <= num17; j++)
									{
										XmlNode node5 = xmlNodeList3[j];
										if (Operators.CompareString(GetXMLInfoNS(ref ns2, ref node4, "", text12 + ":Section", "Name", j + 1), "None", TextCompare: false) != 0)
										{
											continue;
										}
										int num18 = Conversions.ToInteger(GetXMLInfoNS(ref ns2, ref node5, "", text12 + ":Member", "", 0));
										lngAnzahlTags = lngAnzahlTags + num18 + 1;
										ref string[] reference7 = ref arrTags_strSymbol;
										reference7 = (string[])Utils.CopyArray(reference7, new string[(int)lngAnzahlTags + 1]);
										ref string[] reference8 = ref arrTags_strAddress;
										reference8 = (string[])Utils.CopyArray(reference8, new string[(int)lngAnzahlTags + 1]);
										ref string[] reference9 = ref arrTags_strAddressSDF;
										reference9 = (string[])Utils.CopyArray(reference9, new string[(int)lngAnzahlTags + 1]);
										ref string[] reference10 = ref arrTags_strAddressAWL;
										reference10 = (string[])Utils.CopyArray(reference10, new string[(int)lngAnzahlTags + 1]);
										ref string[] reference11 = ref arrTags_strDataType;
										reference11 = (string[])Utils.CopyArray(reference11, new string[(int)lngAnzahlTags + 1]);
										ref string[] reference12 = ref arrTags_strComment;
										reference12 = (string[])Utils.CopyArray(reference12, new string[(int)lngAnzahlTags + 1]);
										node5.SelectNodes(text12 + ":Section", ns2);
										long num19 = num18;
										for (long num20 = 1L; num20 <= num19; num20++)
										{
											array = new string[20];
											XmlNode node6 = node5.SelectNodes(text12 + ":Member", ns2)[(int)(num20 - 1)];
											string xMLInfoNS3 = GetXMLInfoNS(ref ns2, ref node5, "", text12 + ":Member", "Name", (int)num20);
											string xMLInfoNS4 = GetXMLInfoNS(ref ns2, ref node5, "", text12 + ":Member", "Datatype", (int)num20);
											string text13 = GetXMLInfoNS(ref ns2, ref node6, text12 + ":Comment", text12 + ":MultiLanguageText", "Lang", -1);
											if (Strings.InStr(text13, "\r\n") > 0)
											{
												text13 = text13;
											}
											text13 = Strings.Replace(text13, "\r\n", " ");
											int num21 = Conversions.ToInteger(GetXMLInfoNS(ref ns2, ref node6, text12 + ":Comment", text12 + ":MultiLanguageText", "Lang", 0));
											bool flag3 = false;
											long num22 = num21;
											for (long num23 = 1L; num23 <= num22; num23++)
											{
												string xMLInfoNS5 = GetXMLInfoNS(ref ns2, ref node6, text12 + ":Comment", text12 + ":MultiLanguageText", "Lang", (int)num23);
												string text14 = node6.SelectNodes(text12 + ":MultiLanguageText", ns2)[(int)(num23 - 1)].InnerText;
												if (Strings.InStr(text14, "\r\n") > 0)
												{
													text14 = text14;
												}
												text14 = Strings.Replace(text14, "\r\n", " ");
												if (Operators.CompareString(xMLInfoNS5, strAkutelleMultiLanguage, TextCompare: false) == 0)
												{
													text3 = text14;
													flag3 = true;
												}
												long num24 = Information.UBound(arrstr_Sprachkennungen);
												for (long num25 = 1L; num25 <= num24; num25++)
												{
													if (Operators.CompareString(arrstr_Sprachkennungen[(int)num25], xMLInfoNS5, TextCompare: false) == 0)
													{
														array[(int)(num25 + 9)] = text14;
														break;
													}
												}
												if (!flag3)
												{
													text3 = "";
												}
											}
											if (Operators.CompareString(text3, "", TextCompare: false) == 0)
											{
												long num26 = num21;
												for (long num23 = 1L; num23 <= num26; num23++)
												{
													string xMLInfoNS5 = GetXMLInfoNS(ref ns2, ref node6, text12 + ":Comment", text12 + ":MultiLanguageText", "Lang", (int)num23);
													string text14 = node6.SelectNodes(text12 + ":MultiLanguageText", ns2)[(int)(num23 - 1)].InnerText;
													if (Strings.InStr(text14, "\r\n") > 0)
													{
														text14 = text14;
													}
													text14 = Strings.Replace(text14, "\r\n", " ");
													if (Operators.CompareString(xMLInfoNS5, "en-US", TextCompare: false) == 0)
													{
														text3 = text14;
														break;
													}
													text3 = "";
												}
											}
											if (Operators.CompareString(text3, "", TextCompare: false) != 0)
											{
												text13 = text3;
											}
											int num27 = Conversions.ToInteger(GetXMLInfoNS(ref ns2, ref node6, "", text12 + ":Member", "", 0));
											if (flag4)
											{
												num28--;
												if (num28 < 0)
												{
													flag4 = false;
													text11 = "";
													num29 = num15;
													if (unchecked(num29 % 2) > 0)
													{
														num29++;
													}
													num16 = -1L;
													num13 = num29;
													num14 = num13;
													num15 = num13;
												}
											}
											switch (xMLInfoNS4)
											{
											case "Bool":
												num16++;
												num29 = num13;
												if (num16 > 7)
												{
													num16 = 0L;
													num29++;
												}
												num13 = num29;
												num14 = num29 + 1;
												num15 = ((unchecked(num13 % 2) != 0L) ? (num13 + 1) : (num13 + 2));
												text15 = "";
												break;
											case "Byte":
											case "Char":
											case "SInt":
											case "USInt":
												num29 = num14;
												num16 = -1L;
												num13 = num29 + 1;
												num14 = num29 + 1;
												num15 = num13;
												text15 = "B";
												break;
											case "Word":
											case "Int":
											case "UInt":
											case "S5Time":
												num29 = num15;
												if (unchecked(num29 % 2) > 0)
												{
													num29++;
												}
												num16 = -1L;
												num13 = num29 + 2;
												num14 = num13;
												num15 = num13;
												text15 = "W";
												break;
											case "Struct":
												flag4 = true;
												num28 = num27;
												break;
											default:
												num29 = num15;
												if (unchecked(num29 % 2) > 0)
												{
													num29++;
												}
												num16 = -1L;
												num13 = num29 + 4;
												num14 = num13;
												num15 = num13;
												text15 = "D";
												break;
											}
											switch (xMLInfoNS4)
											{
											case "Bool":
											case "BOOL":
												text7 = text10 + text15 + Conversion.Str(num29) + "." + Conversions.ToString(num16);
												break;
											case "Struct":
												text11 = "." + xMLInfoNS3;
												break;
											default:
												text7 = text10 + text15 + Conversion.Str(num29);
												break;
											}
											if (Operators.CompareString(xMLInfoNS4, "Struct", TextCompare: false) == 0)
											{
												continue;
											}
											arrTags_strSymbol[(int)(num3 + num4)] = xMLInfoNS + text11 + "." + xMLInfoNS3;
											arrTags_strAddress[(int)(num3 + num4)] = text7;
											arrTags_strDataType[(int)(num3 + num4)] = xMLInfoNS4;
											arrTags_strComment[(int)(num3 + num4)] = text13;
											xMLInfo = arrTags_strAddressAWL[(int)num4];
											arrTags_strAddressAWL[(int)(num3 + num4)] = MakeSDFLine(ref SDFZielDatei, ref InfoZielDatei, xMLInfoNS + text11 + "." + xMLInfoNS3, text7, xMLInfoNS4, text13, 0, ref arrstr_SymbolGesamtAbsolut, ref arrstr_SymbolGesamtSymb, ref arrstr_SymbolGesamtSymbKommentar, ref lngAnzahlSymbolGesamt);
											num4++;
											string text16 = Strings.Replace(text7, " ", "");
											if (Strings.Len(text16) > 2)
											{
												if ((Operators.CompareString(Strings.Left(text16, 2), "%I", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(text16, 2), "%E", TextCompare: false) == 0))
												{
													AddArrSymbolic(text16, xMLInfoNS + text11 + "." + xMLInfoNS3, xMLInfoNS4, ref array, ref arrstr_SymbolE);
												}
												if ((Operators.CompareString(Strings.Left(text16, 2), "%Q", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(text16, 2), "%A", TextCompare: false) == 0))
												{
													AddArrSymbolic(text16, xMLInfoNS + text11 + "." + xMLInfoNS3, xMLInfoNS4, ref array, ref arrstr_SymbolA);
												}
												if (Operators.CompareString(Strings.Left(text16, 2), "%M", TextCompare: false) == 0)
												{
													AddArrSymbolic(text16, xMLInfoNS + text11 + "." + xMLInfoNS3, xMLInfoNS4, ref array, ref arrstr_SymbolM);
												}
												if (Operators.CompareString(Strings.Left(text16, 2), "%T", TextCompare: false) == 0)
												{
													AddArrSymbolic(text16, xMLInfoNS + text11 + "." + xMLInfoNS3, xMLInfoNS4, ref array, ref arrstr_SymbolT);
												}
												if ((Operators.CompareString(Strings.Left(text16, 2), "%C", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(text16, 2), "%Z", TextCompare: false) == 0))
												{
													AddArrSymbolic(text16, xMLInfoNS + text11 + "." + xMLInfoNS3, xMLInfoNS4, ref array, ref arrstr_SymbolZ);
												}
											}
										}
									}
									flag = true;
								}
							}
						}
					}
					if (flag)
					{
						continue;
					}
					arrTags_strSymbol[(int)(num3 + num4)] = xMLInfoNS;
					arrTags_strAddress[(int)(num3 + num4)] = text7;
					arrTags_strDataType[(int)(num3 + num4)] = xMLInfoNS2;
					arrTags_strComment[(int)(num3 + num4)] = multilingualTextSDF;
					xMLInfo = arrTags_strAddressAWL[(int)num4];
					arrTags_strAddressAWL[(int)(num3 + num4)] = MakeSDFLine(ref SDFZielDatei, ref InfoZielDatei, xMLInfoNS, text7, xMLInfoNS2, multilingualTextSDF, 0, ref arrstr_SymbolGesamtAbsolut, ref arrstr_SymbolGesamtSymb, ref arrstr_SymbolGesamtSymbKommentar, ref lngAnzahlSymbolGesamt);
					num4++;
					if (Strings.Len(text7) > 2)
					{
						if ((Operators.CompareString(Strings.Left(text7, 2), "%I", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(text7, 2), "%E", TextCompare: false) == 0))
						{
							AddArrSymbolic(text7, xMLInfoNS, xMLInfoNS2, ref arrstr_Comment, ref arrstr_SymbolE);
						}
						if ((Operators.CompareString(Strings.Left(text7, 2), "%Q", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(text7, 2), "%A", TextCompare: false) == 0))
						{
							AddArrSymbolic(text7, xMLInfoNS, xMLInfoNS2, ref arrstr_Comment, ref arrstr_SymbolA);
						}
						if (Operators.CompareString(Strings.Left(text7, 2), "%M", TextCompare: false) == 0)
						{
							AddArrSymbolic(text7, xMLInfoNS, xMLInfoNS2, ref arrstr_Comment, ref arrstr_SymbolM);
						}
						if (Operators.CompareString(Strings.Left(text7, 2), "%T", TextCompare: false) == 0)
						{
							AddArrSymbolic(text7, xMLInfoNS, xMLInfoNS2, ref arrstr_Comment, ref arrstr_SymbolT);
						}
						if ((Operators.CompareString(Strings.Left(text7, 2), "%C", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(text7, 2), "%Z", TextCompare: false) == 0))
						{
							AddArrSymbolic(text7, xMLInfoNS, xMLInfoNS2, ref arrstr_Comment, ref arrstr_SymbolZ);
						}
					}
				}
				num = 5L;
				if ((Operators.CompareString(strFkt, "New", TextCompare: false) == 0) | (Operators.CompareString(strFkt, "New1", TextCompare: false) == 0))
				{
					long num30 = num3 + num6;
					arrTags_strSymbol[(int)num30] = arg_arrstr_KeyWords[1];
					arrTags_strAddress[(int)num30] = "%UDT 998";
					arrTags_strAddressSDF[(int)num30] = "UDT  998";
					arrTags_strAddressAWL[(int)num30] = "UDT 998";
					arrTags_strDataType[(int)num30] = "UDT  998";
					arrTags_strComment[(int)num30] = "User-IF message-FB";
					arrTags_strAddressAWL[(int)num30] = MakeSDFLine(ref SDFZielDatei, ref InfoZielDatei, arrTags_strSymbol[(int)num30], arrTags_strAddress[(int)num30], arrTags_strDataType[(int)num30], arrTags_strComment[(int)num30], 0, ref arrstr_SymbolGesamtAbsolut, ref arrstr_SymbolGesamtSymb, ref arrstr_SymbolGesamtSymbKommentar, ref lngAnzahlSymbolGesamt);
					num30++;
					arrTags_strSymbol[(int)num30] = arg_arrstr_KeyWords[2];
					arrTags_strAddress[(int)num30] = "%UDT 999";
					arrTags_strAddressSDF[(int)num30] = "UDT  999";
					arrTags_strAddressAWL[(int)num30] = "UDT 999";
					arrTags_strDataType[(int)num30] = "UDT  999";
					arrTags_strComment[(int)num30] = "standard sequence-DB";
					arrTags_strAddressAWL[(int)num30] = MakeSDFLine(ref SDFZielDatei, ref InfoZielDatei, arrTags_strSymbol[(int)num30], arrTags_strAddress[(int)num30], arrTags_strDataType[(int)num30], arrTags_strComment[(int)num30], 0, ref arrstr_SymbolGesamtAbsolut, ref arrstr_SymbolGesamtSymb, ref arrstr_SymbolGesamtSymbKommentar, ref lngAnzahlSymbolGesamt);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text17 = "Error 210," + Conversions.ToString(num) + "," + Conversions.ToString(intFBNr) + " " + text2 + " : " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text17, Clear: false);
				}
				GUI.AddListBoxStatus(text17, Clear: false);
				InfoZielDatei.WriteLine(text17);
				result = Conversions.ToString(Value: false);
				ProjectData.ClearProjectError();
				goto IL_16a9;
			}
			result = Conversions.ToString(Value: true);
			goto IL_16a9;
		}
		IL_16a9:
		return result;
	}

	private string AddArrSymbolic(string strOperandAbs, string strOperandSym, string strOperandDataTyp, ref string[] arrstr_Comment, ref string[,] arrstr_Symbol)
	{
		string text = "";
		long num = 1L;
		long num2 = Conversions.ToLong(arrstr_Symbol[0, 0]);
		string result;
		checked
		{
			num2++;
			if (num2 >= Information.UBound(arrstr_Symbol))
			{
				long num3 = Conversions.ToLong(arrstr_Symbol[0, 1]);
				arrstr_Symbol = (string[,])Utils.CopyArray(arrstr_Symbol, new string[(int)num3 + 1, (int)(num2 + 1000) + 1]);
			}
			arrstr_Symbol[0, 0] = Conversions.ToString(num2);
			arrstr_Symbol[1, (int)num2] = strOperandAbs;
			arrstr_Symbol[2, (int)num2] = strOperandSym;
			arrstr_Symbol[3, (int)num2] = strOperandDataTyp;
			if (Strings.Len(strOperandAbs) > 1)
			{
				arrstr_Symbol[6, (int)num2] = Strings.Right(strOperandAbs, Strings.Len(strOperandAbs) - 1);
			}
			if (Operators.CompareString(arrstr_Comment[10], null, TextCompare: false) != 0)
			{
				arrstr_Symbol[10, (int)num2] = "en-US: " + arrstr_Comment[10];
			}
			if (Operators.CompareString(arrstr_Comment[11], null, TextCompare: false) != 0)
			{
				arrstr_Symbol[11, (int)num2] = "de-DE: " + arrstr_Comment[11];
			}
			if (Operators.CompareString(arrstr_Comment[12], null, TextCompare: false) != 0)
			{
				arrstr_Symbol[12, (int)num2] = "pt-PT: " + arrstr_Comment[12];
			}
			if (Operators.CompareString(arrstr_Comment[13], null, TextCompare: false) != 0)
			{
				arrstr_Symbol[13, (int)num2] = "es-ES: " + arrstr_Comment[13];
			}
			if (Operators.CompareString(arrstr_Comment[14], null, TextCompare: false) != 0)
			{
				arrstr_Symbol[14, (int)num2] = "it-IT: " + arrstr_Comment[14];
			}
			if (Operators.CompareString(arrstr_Comment[15], null, TextCompare: false) != 0)
			{
				arrstr_Symbol[15, (int)num2] = "nl-BE: " + arrstr_Comment[15];
			}
			if (Operators.CompareString(arrstr_Comment[16], null, TextCompare: false) != 0)
			{
				arrstr_Symbol[16, (int)num2] = "fr-FR: " + arrstr_Comment[16];
			}
			if (Operators.CompareString(arrstr_Comment[17], null, TextCompare: false) != 0)
			{
				arrstr_Symbol[17, (int)num2] = "bg-BG: " + arrstr_Comment[17];
			}
			if (Operators.CompareString(arrstr_Comment[18], null, TextCompare: false) != 0)
			{
				arrstr_Symbol[18, (int)num2] = "tr-TR: " + arrstr_Comment[18];
			}
			if (Operators.CompareString(arrstr_Comment[19], null, TextCompare: false) != 0)
			{
				arrstr_Symbol[19, (int)num2] = "pl-PL: " + arrstr_Comment[19];
			}
			try
			{
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = "Error 234," + Conversions.ToString(num) + ", " + text + " : " + ex2.Message;
				ProjectData.ClearProjectError();
				goto IL_02b8;
			}
			result = "True";
			goto IL_02b8;
		}
		IL_02b8:
		return result;
	}

	private string MakeSDFLine(ref StreamWriter SDFZielDatei, ref StreamWriter InfoZielDatei, string strSymbol, string strAdresse, string strDataType, string strComment, int Fkt, ref string[] arrstr_SymbolGesamtAbsolut, ref string[] arrstr_SymbolGesamtSymb, ref string[] arrstr_SymbolGesamtSymbKommentar, ref long lngAnzahlSymbolGesamt)
	{
		checked
		{
			string result;
			try
			{
				lngAnzahlSymbolGesamt++;
				if (Information.UBound(arrstr_SymbolGesamtAbsolut) < lngAnzahlSymbolGesamt)
				{
					arrstr_SymbolGesamtAbsolut = (string[])Utils.CopyArray(arrstr_SymbolGesamtAbsolut, new string[(int)(lngAnzahlSymbolGesamt + 5000) + 1]);
					arrstr_SymbolGesamtSymb = (string[])Utils.CopyArray(arrstr_SymbolGesamtSymb, new string[(int)(lngAnzahlSymbolGesamt + 5000) + 1]);
					arrstr_SymbolGesamtSymbKommentar = (string[])Utils.CopyArray(arrstr_SymbolGesamtSymbKommentar, new string[(int)(lngAnzahlSymbolGesamt + 5000) + 1]);
				}
				string expression = "";
				if (Strings.Len(strAdresse) > 1)
				{
					expression = Strings.Right(strAdresse, Strings.Len(strAdresse) - 1);
				}
				string text = Strings.Replace(expression, " ", "");
				arrstr_SymbolGesamtAbsolut[(int)lngAnzahlSymbolGesamt] = text;
				arrstr_SymbolGesamtSymb[(int)lngAnzahlSymbolGesamt] = strSymbol;
				arrstr_SymbolGesamtSymbKommentar[(int)lngAnzahlSymbolGesamt] = strComment;
				string text2;
				if (Strings.Len(strSymbol) > 40)
				{
					text2 = Strings.Left(strSymbol, 40);
				}
				else
				{
					text2 = strSymbol;
					text2 += Strings.Mid("                                                                                ", 1, 40 - Strings.Len(strSymbol));
				}
				string text3 = strAdresse;
				string left = Strings.Mid(strAdresse, 3, 1);
				string text4;
				string text5;
				if (Operators.CompareString(left, Conversions.ToString(0), TextCompare: false) >= 0 && Operators.CompareString(left, Conversions.ToString(9), TextCompare: false) <= 0)
				{
					text4 = Strings.Mid(strAdresse, 2, 1);
					text5 = Strings.Right(strAdresse, Strings.Len(strAdresse) - 2);
				}
				else
				{
					string left2 = Strings.Mid(strAdresse, 4, 1);
					if (Operators.CompareString(left2, Conversions.ToString(0), TextCompare: false) >= 0 && Operators.CompareString(left2, Conversions.ToString(9), TextCompare: false) <= 0)
					{
						text4 = Strings.Mid(strAdresse, 2, 2);
						text5 = Strings.Right(strAdresse, Strings.Len(strAdresse) - 3);
					}
					else
					{
						text4 = Strings.Mid(strAdresse, 2, 3);
						text5 = Strings.Right(strAdresse, Strings.Len(strAdresse) - 4);
					}
				}
				if (Fkt != 1)
				{
					text4 = MnemonikAdresse(text4, GUI.bMneInt);
				}
				int num;
				if (Strings.Len(text5) <= 2)
				{
					num = 9 - Strings.Len(text4) - Strings.Len(text5);
				}
				else
				{
					num = ((Operators.CompareString(Strings.Mid(text5, Strings.Len(text5) - 1, 1), ".", TextCompare: false) != 0) ? (9 - Strings.Len(text4) - Strings.Len(text5)) : (9 - Strings.Len(text4) - Strings.Len(text5) + 2));
				}
				string text6 = text4;
				long num2 = num;
				for (long num3 = 1L; num3 <= num2; num3++)
				{
					text6 += " ";
				}
				text6 += text5;
				text3 = text6;
				text3 += Strings.Mid("                                                                                ", 1, 12 - Strings.Len(text6));
				string text7 = strDataType;
				text7 = ((strDataType.Length <= 10) ? (text7 + Strings.Mid("                                                                                ", 1, 10 - Strings.Len(strDataType))) : text7);
				string text8 = strComment;
				if (Strings.Len(text8) < 80)
				{
					text8 += Strings.Mid("                                                                                ", 1, 80 - Strings.Len(strComment));
				}
				if (Strings.Len(text8) > 80)
				{
					text8 = Strings.Left(text8, 80);
				}
				string value = "\"" + text2 + "\",\"" + text3 + "\",\"" + text7 + "\",\"" + text8 + "\"";
				SDFZielDatei.WriteLine(value);
				result = text6;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				long num4 = default;
				string text9 = "Error 221," + Conversions.ToString(num4) + "," + Conversions.ToString(intFBNr) + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text9, Clear: false);
				}
				GUI.AddListBoxStatus(text9, Clear: false);
				InfoZielDatei.WriteLine(text9);
				result = "";
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private string MakeAddress(string strAdresse, int Fkt)
	{
		string left = Strings.Mid(strAdresse, 3, 1);
		checked
		{
			string text;
			string text2;
			if (Operators.CompareString(left, Conversions.ToString(0), TextCompare: false) >= 0 && Operators.CompareString(left, Conversions.ToString(9), TextCompare: false) <= 0)
			{
				text = Strings.Mid(strAdresse, 2, 1);
				text2 = Strings.Right(strAdresse, Strings.Len(strAdresse) - 2);
			}
			else
			{
				string left2 = Strings.Mid(strAdresse, 4, 1);
				if (Operators.CompareString(left2, Conversions.ToString(0), TextCompare: false) >= 0 && Operators.CompareString(left2, Conversions.ToString(9), TextCompare: false) <= 0)
				{
					text = Strings.Mid(strAdresse, 2, 2);
					text2 = Strings.Right(strAdresse, Strings.Len(strAdresse) - 3);
				}
				else
				{
					text = Strings.Mid(strAdresse, 2, 3);
					text2 = Strings.Right(strAdresse, Strings.Len(strAdresse) - 4);
				}
			}
			if (Fkt != 1)
			{
				text = MnemonikAdresse(text, GUI.bMneInt);
			}
			int num;
			if (Strings.Len(text2) <= 2)
			{
				num = 9 - Strings.Len(text) - Strings.Len(text2);
			}
			else
			{
				num = ((Operators.CompareString(Strings.Mid(text2, Strings.Len(text2) - 1, 1), ".", TextCompare: false) != 0) ? (9 - Strings.Len(text) - Strings.Len(text2)) : (9 - Strings.Len(text) - Strings.Len(text2) + 2));
			}
			string text3 = text;
			switch (Strings.Mid(text, 1, 1))
			{
			case "T":
			case "C":
			case "Z":
			{
				long num4 = 7 - Strings.Len(text2);
				for (long num3 = 1L; num3 <= num4; num3++)
				{
					text3 += " ";
				}
				text3 += text2;
				break;
			}
			default:
			{
				long num2 = num - 1;
				for (long num3 = 1L; num3 <= num2; num3++)
				{
					text3 += " ";
				}
				text3 += text2;
				break;
			}
			}
			_ = text3 + Strings.Mid("                                                                                ", 1, 12 - Strings.Len(text3));
			return text3;
		}
	}

	public string FBXML2AWL(ref StreamWriter AwlZielDatei, ref StreamWriter InfoZielDatei, ref StreamWriter LogZielDatei, ref StreamWriter ErrorZielDatei, string strQuellXML, ref string[] arrstr_DBZugriffeFBAbsolut, ref string[] arrstr_DBZugriffeFBSymb, ref string[] arrstr_DBZugriffeFBSymbDBName, ref string[] arrstr_DBZugriffeFBSymbVariableName, ref string[] arrstr_QV, ref string[,,] arrstr_Category, ref string[,] arrstr_Comment, string strPMCLanguage, ref string[,] arrstr_CSVInfo, ref string[,] arrstr_CSVInfoNW, ref string[] arrstr_KeyWords, ref string[,] arrstrFB, ref string[,] arrstrFBInfo, ref string[,] arrstrFBInfoZ, ref long[,] arrlngFBInfo, ref long[,] arrlngFBInfoZ, ref string[,] arrstrSKInfo, ref string[,] arrstrSKInfoZ, ref long[,] arrlngSKInfo, ref long[,] arrlngSKInfoZ, ref string[] arrstrOperand, ref long[,] arrlngOperandInfo, ref string[,] arrstrSKVerweigung)
	{
		XmlDocument Ourxml = new XmlDocument();
		string text = "";
		int[,] array = new int[2, 2];
		string[,] array2 = new string[2, 2];
		string[,] array3 = new string[2, 2];
		string[,] array4 = new string[2, 2];
		_ = new string[2, 2];
		string[] array5 = new string[11];
		string[] array6 = new string[11];
		string[] array7 = new string[11];
		string[] array8 = new string[11];
		int intZeigerDBZugriffeFB = 0;
		string text2 = "";
		string result;
		checked
		{
			_ = (int)arrlngFBInfo[0, 1];
			blnDetailausgabe = GUI.cbExtOutput.Checked;
			blnStatusausgabe = GUI.cbExtOutput.Checked;
			int num = 0;
			array = new int[513, 513];
			array2 = new string[513, 513];
			array3 = new string[513, 513];
			array4 = new string[256, 4];
			_ = new string[513, 2];
			long num2 = 0L;
			if (MySettingsProperty.Settings.PlnEng)
			{
				strAkutelleMultiLanguage = "en-US";
			}
			else if (MySettingsProperty.Settings.PlnGer)
			{
				strAkutelleMultiLanguage = "de-DE";
			}
			else if (MySettingsProperty.Settings.PlnSpa)
			{
				strAkutelleMultiLanguage = "es-ES";
			}
			else if (MySettingsProperty.Settings.PlnFre)
			{
				strAkutelleMultiLanguage = "fr-FR";
			}
			else if (MySettingsProperty.Settings.PlnFle)
			{
				strAkutelleMultiLanguage = "nl-BE";
			}
			else if (MySettingsProperty.Settings.PlnIta)
			{
				strAkutelleMultiLanguage = "it-IT";
			}
			else if (MySettingsProperty.Settings.PlnPor)
			{
				strAkutelleMultiLanguage = "pt-PT";
			}
			else if (MySettingsProperty.Settings.PlnOth)
			{
				strAkutelleMultiLanguage = "pl-PL";
			}
			else if (MySettingsProperty.Settings.PlnTur)
			{
				strAkutelleMultiLanguage = "tr-TR";
			}
			else if (MySettingsProperty.Settings.PlnBul)
			{
				strAkutelleMultiLanguage = "bg-BG";
			}
			else
			{
				strAkutelleMultiLanguage = "en-US";
			}
			try
			{
				Ourxml.Load(strQuellXML);
				num2 = 1L;
				XmlNamespaceManager OurNSmgr = new XmlNamespaceManager(Ourxml.NameTable);
				OurNSmgr.AddNamespace("ns", "");
				OurNSmgr.AddNamespace("nsAWL", strAddNamespaceNsAWL);
				OurNSmgr.AddNamespace("nsKOP", strAddNamespaceNsKOP);
				OurNSmgr.AddNamespace("nsIF", strAddNamespaceNsIF);
				num2 = 2L;
				intFBNr = 0L;
				XmlNode nodeHeader = Ourxml.DocumentElement.SelectNodes(".//SW.Blocks.FB/AttributeList")[0];
				XmlNode nodeMTxt = Ourxml.DocumentElement.SelectNodes(".//SW.Blocks.FB/ObjectList")[0];
				string strFBNrTyp = "";
				string strUDT99xName = "";
				FB_AWL_Header(ref AwlZielDatei, ref InfoZielDatei, ref ErrorZielDatei, ref Ourxml, ref OurNSmgr, ref nodeHeader, ".//nsIF", ref nodeMTxt, "", ref strFBNrTyp, ref strUDT99xName, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, ref arrstrSKVerweigung);
				num2 = 3L;
				text2 = GetXMLInfo(ref nodeHeader, "Name", "", -1);
				if (Operators.CompareString(Strings.Right(strFBNrTyp, 2), "SK", TextCompare: false) == 0)
				{
					string text3 = Conversions.ToString(intFBNr);
					arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text3 + ".DBX   26.0";
					arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[4];
					arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
					arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[4];
					intZeigerDBZugriffeFB++;
					if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
					{
						arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
					}
					arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text3 + ".DBX   26.1";
					arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[5];
					arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
					arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[5];
					intZeigerDBZugriffeFB++;
					if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
					{
						arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
					}
					arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text3 + ".DBX   26.5";
					arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[13];
					arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
					arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[13];
					intZeigerDBZugriffeFB++;
					if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
					{
						arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
					}
					arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text3 + ".DBX   26.2";
					arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[14];
					arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
					arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[14];
					intZeigerDBZugriffeFB++;
					if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
					{
						arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
					}
					arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text3 + ".DBX   26.3";
					arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[15];
					arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
					arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[15];
					intZeigerDBZugriffeFB++;
					if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
					{
						arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
					}
					arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text3 + ".DBX   26.6";
					arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[16];
					arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
					arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[16];
					intZeigerDBZugriffeFB++;
					if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
					{
						arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
					}
					arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text3 + ".DBX   26.7";
					arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[17];
					arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
					arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[17];
					intZeigerDBZugriffeFB++;
					if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
					{
						arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
					}
					arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text3 + ".DBX   26.4";
					arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[18];
					arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
					arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + ".PS_" + arrstr_KeyWords[18];
					intZeigerDBZugriffeFB++;
					if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
					{
						arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
					}
				}
				intZaehlerGenerieteLabels = 100L;
				XmlNodeList xmlNodeList = Ourxml.DocumentElement.SelectNodes(".//SW.Blocks.FB/ObjectList/SW.Blocks.CompileUnit");
				num2 = 4L;
				string text4 = "Network.Count = " + Conversions.ToString(xmlNodeList.Count);
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text4, Clear: false);
				}
				InfoZielDatei.WriteLine(text4);
				arrstr_CSVInfoNW[0, 5] = "0";
				int num3 = xmlNodeList.Count - 1;
				string strNWLabel = default;
				int num15 = default;
				int num20 = default;
				string text12 = default;
				string text13 = default;
				string text7;
				int k;
				for (int i = 0; i <= num3; i++)
				{
					if (i == xmlNodeList.Count - 1)
					{
						blnLastNetwork = true;
					}
					else
					{
						blnLastNetwork = false;
					}
					num2 = 10000 * (i + 1);
					int num4 = i + 1;
					arrstrSKInfoZ[142, 0] = Conversions.ToString(num4);
					if (blnDetailausgabe)
					{
						GUI.AddListBoxStatus("FB" + Conversions.ToString(intFBNr) + ": Convert Network " + Conversions.ToString(i + 1), Clear: false);
					}
					text4 = " ";
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
					text4 = " ";
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
					XmlNode node = xmlNodeList[i];
					string value = node.Attributes.GetNamedItem("ID").Value;
					int num5 = Convert.ToInt32(value, 16);
					text4 = "i=" + Conversions.ToString(i) + " ID=" + value;
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
					text4 = "Network " + Conversions.ToString(num5);
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
					XmlNode node2 = node.SelectSingleNode("ObjectList");
					string multilingualNetworkTitle = GetMultilingualNetworkTitle(ref OurNSmgr, ref node2, "Title");
					string text5 = "";
					int num6 = 0;
					bool flag = false;
					bool flag2 = false;
					if (Strings.Len(multilingualNetworkTitle) < 127)
					{
						text5 = multilingualNetworkTitle;
					}
					else
					{
						int num7 = Strings.Len(multilingualNetworkTitle);
						for (int j = 1; j <= num7; j++)
						{
							string text6 = Strings.Mid(multilingualNetworkTitle, j, 1);
							num6++;
							if ((Operators.CompareString(text6, " ", TextCompare: false) != 0) & !flag)
							{
								flag = true;
							}
							else if (flag & (num6 >= 127))
							{
								flag2 = true;
							}
							if (Operators.CompareString(text6, " ", TextCompare: false) == 0)
							{
								num6 = 0;
							}
							if (flag2)
							{
								text5 = text5 + " " + text6;
								flag2 = false;
								flag = false;
								num6 = 0;
							}
							else
							{
								text5 += text6;
							}
						}
					}
					if (Operators.CompareString(Strings.Mid(strFBNrTyp, 6, 2), "SK", TextCompare: false) == 0 && Strings.Len(text5) > 120)
					{
						text5 = Strings.Left(text5, 119) + "~";
					}
					text7 = "NETWORK";
					AwlZielDatei.WriteLine(text7);
					WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text7, ref arrstrSKVerweigung);
					string text8 = (strAktuellNWTitle = text5);
					strAktuellFBNameNWTitle = "[" + arrstrSeqFBName[(int)intFBNr] + "] " + text8;
					if (Operators.CompareString(Strings.Mid(strFBNrTyp, 6, 2), "SK", TextCompare: false) == 0 && Strings.Len(strAktuellFBNameNWTitle) > 120)
					{
						strAktuellFBNameNWTitle = Strings.Left(strAktuellFBNameNWTitle, 119) + "~";
					}
					text7 = "TITLE =" + text5;
					AwlZielDatei.WriteLine(text7);
					WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text7, ref arrstrSKVerweigung);
					string strFBNrNWNr = strFBNrTyp + ";" + Conversions.ToString(i + 1);
					arrstr_CSVInfo[0, 1] = Strings.Left(strFBNrTyp, 4);
					arrstr_CSVInfo[0, 2] = text2;
					arrstr_CSVInfo[0, 3] = Strings.Right(strFBNrTyp, 2);
					arrstr_CSVInfoNW[0, 1] = Strings.Left(strFBNrTyp, 4);
					arrstr_CSVInfoNW[0, 2] = text2;
					arrstr_CSVInfoNW[0, 3] = Strings.Right(strFBNrTyp, 2);
					arrstr_CSVInfoNW[0, 5] = Conversions.ToString(i + 1);
					node.SelectSingleNode("ObjectList");
					text5 = GetMultilingualNetworkTitle(ref OurNSmgr, ref node2, "Comment");
					if (Strings.Len(text5) > 1)
					{
						int num8 = Strings.Len(text5);
						for (int j = 1; j <= num8; j++)
						{
							if (Operators.CompareString(Strings.Mid(text5, j, 1), " ", TextCompare: false) != 0)
							{
								if ((j > 1) & (j < Strings.Len(text5)))
								{
									text5 = Strings.Right(text5, Strings.Len(text5) - j + 1);
								}
								break;
							}
						}
					}
					text5 = Strings.Replace(text5, "\r\n", "\r\n//");
					text5 = "//" + text5;
					if (Operators.CompareString(text5, "//", TextCompare: false) == 0)
					{
						text5 = "";
					}
					multilingualNetworkTitle = text5;
					text5 = "";
					num6 = 0;
					flag = false;
					flag2 = false;
					if (Strings.Len(multilingualNetworkTitle) < 127)
					{
						text5 = multilingualNetworkTitle;
					}
					else
					{
						int num9 = Strings.Len(multilingualNetworkTitle);
						for (int j = 1; j <= num9; j++)
						{
							string text6 = Strings.Mid(multilingualNetworkTitle, j, 1);
							num6++;
							if ((Operators.CompareString(text6, " ", TextCompare: false) != 0) & !flag)
							{
								flag = true;
							}
							else if (flag & (num6 >= 127))
							{
								flag2 = true;
							}
							if (Operators.CompareString(text6, " ", TextCompare: false) == 0)
							{
								num6 = 0;
							}
							if (flag2)
							{
								text5 = text5 + " " + text6;
								flag2 = false;
								flag = false;
								num6 = 0;
							}
							else
							{
								text5 += text6;
							}
						}
					}
					string text9 = text5;
					int num10 = Strings.InStr(1, text9, "Title_deutsch", CompareMethod.Text);
					int num11 = Strings.InStr(1, text9, "Title_deutsch ", CompareMethod.Text);
					text5 = ((!((num10 > 0) & (num11 == 0))) ? text9 : (Strings.Mid(text9, 1, num10 + 12) + " " + Strings.Mid(text9, num10 + 13, Strings.Len(text9) - num10 - 12)));
					text9 = text5;
					num10 = Strings.InStr(1, text9, "Title_english", CompareMethod.Text);
					num11 = Strings.InStr(1, text9, "Title_english ", CompareMethod.Text);
					text5 = ((!((num10 > 0) & (num11 == 0))) ? text9 : (Strings.Mid(text9, 1, num10 + 12) + " " + Strings.Mid(text9, num10 + 13, Strings.Len(text9) - num10 - 12)));
					text9 = text5;
					num10 = Strings.InStr(1, text9, "Title_portugues", CompareMethod.Text);
					num11 = Strings.InStr(1, text9, "Title_portugues ", CompareMethod.Text);
					text5 = ((!((num10 > 0) & (num11 == 0))) ? text9 : (Strings.Mid(text9, 1, num10 + 14) + " " + Strings.Mid(text9, num10 + 15, Strings.Len(text9) - num10 - 14)));
					text9 = text5;
					num10 = Strings.InStr(1, text9, "Title_espanol", CompareMethod.Text);
					num11 = Strings.InStr(1, text9, "Title_espanol ", CompareMethod.Text);
					text5 = ((!((num10 > 0) & (num11 == 0))) ? text9 : (Strings.Mid(text9, 1, num10 + 12) + " " + Strings.Mid(text9, num10 + 13, Strings.Len(text9) - num10 - 12)));
					text9 = text5;
					num10 = Strings.InStr(1, text9, "Title_italiano", CompareMethod.Text);
					num11 = Strings.InStr(1, text9, "Title_italiano ", CompareMethod.Text);
					text5 = ((!((num10 > 0) & (num11 == 0))) ? text9 : (Strings.Mid(text9, 1, num10 + 13) + " " + Strings.Mid(text9, num10 + 14, Strings.Len(text9) - num10 - 13)));
					text9 = text5;
					num10 = Strings.InStr(1, text9, "Title_flaemisch", CompareMethod.Text);
					num11 = Strings.InStr(1, text9, "Title_flaemisch ", CompareMethod.Text);
					text5 = ((!((num10 > 0) & (num11 == 0))) ? text9 : (Strings.Mid(text9, 1, num10 + 14) + " " + Strings.Mid(text9, num10 + 15, Strings.Len(text9) - num10 - 14)));
					text9 = text5;
					num10 = Strings.InStr(1, text9, "Title_francais", CompareMethod.Text);
					num11 = Strings.InStr(1, text9, "Title_francais ", CompareMethod.Text);
					text5 = ((!((num10 > 0) & (num11 == 0))) ? text9 : (Strings.Mid(text9, 1, num10 + 13) + " " + Strings.Mid(text9, num10 + 14, Strings.Len(text9) - num10 - 13)));
					text9 = text5;
					num10 = Strings.InStr(1, text9, "Title_tuerk", CompareMethod.Text);
					num11 = Strings.InStr(1, text9, "Title_tuerk ", CompareMethod.Text);
					text5 = ((!((num10 > 0) & (num11 == 0))) ? text9 : (Strings.Mid(text9, 1, num10 + 10) + " " + Strings.Mid(text9, num10 + 11, Strings.Len(text9) - num10 - 10)));
					text9 = text5;
					num10 = Strings.InStr(1, text9, "Title_bulgarski", CompareMethod.Text);
					num11 = Strings.InStr(1, text9, "Title_bulgarski ", CompareMethod.Text);
					text5 = ((!((num10 > 0) & (num11 == 0))) ? text9 : (Strings.Mid(text9, 1, num10 + 14) + " " + Strings.Mid(text9, num10 + 15, Strings.Len(text9) - num10 - 14)));
					text9 = text5;
					num10 = Strings.InStr(1, text9, "Title_polski", CompareMethod.Text);
					num11 = Strings.InStr(1, text9, "Title_polski ", CompareMethod.Text);
					text5 = ((!((num10 > 0) & (num11 == 0))) ? text9 : (Strings.Mid(text9, 1, num10 + 11) + " " + Strings.Mid(text9, num10 + 12, Strings.Len(text9) - num10 - 11)));
					AwlZielDatei.WriteLine(text5);
					WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text5, ref arrstrSKVerweigung);
					string text10 = text5;
					strAktuellNWComment = text5;
					strAktuellFBNameNWComment = text5;
					if ((unchecked(0 - (((Strings.Len(strAktuellFBNameNWComment) > 5) & (Operators.CompareString(Strings.Left(strAktuellFBNameNWComment, 2), "//", TextCompare: false) == 0)) ? 1 : 0)) & Strings.InStr(strAktuellFBNameNWComment, "Title_")) != 0)
					{
						strAktuellFBNameNWComment = Strings.Replace(strAktuellFBNameNWComment, "Title_deutsch ", "Title_deutsch [" + arrstrSeqFBName[(int)intFBNr] + "] ");
						strAktuellFBNameNWComment = Strings.Replace(strAktuellFBNameNWComment, "Title_english ", "Title_english [" + arrstrSeqFBName[(int)intFBNr] + "] ");
						strAktuellFBNameNWComment = Strings.Replace(strAktuellFBNameNWComment, "Title_portugues ", "Title_portugues [" + arrstrSeqFBName[(int)intFBNr] + "] ");
						strAktuellFBNameNWComment = Strings.Replace(strAktuellFBNameNWComment, "Title_espanol ", "Title_espanol [" + arrstrSeqFBName[(int)intFBNr] + "] ");
						strAktuellFBNameNWComment = Strings.Replace(strAktuellFBNameNWComment, "Title_italiano ", "Title_italiano [" + arrstrSeqFBName[(int)intFBNr] + "] ");
						strAktuellFBNameNWComment = Strings.Replace(strAktuellFBNameNWComment, "Title_flaemisch ", "Title_flaemisch [" + arrstrSeqFBName[(int)intFBNr] + "] ");
						strAktuellFBNameNWComment = Strings.Replace(strAktuellFBNameNWComment, "Title_francais ", "Title_francais [" + arrstrSeqFBName[(int)intFBNr] + "] ");
						strAktuellFBNameNWComment = Strings.Replace(strAktuellFBNameNWComment, "Title_tuerk ", "Title_tuerk [" + arrstrSeqFBName[(int)intFBNr] + "] ");
						strAktuellFBNameNWComment = Strings.Replace(strAktuellFBNameNWComment, "Title_bulgarski ", "Title_bulgarski [" + arrstrSeqFBName[(int)intFBNr] + "] ");
						strAktuellFBNameNWComment = Strings.Replace(strAktuellFBNameNWComment, "Title_polski ", "Title_polski [" + arrstrSeqFBName[(int)intFBNr] + "] ");
						strAktuellFBNameNWComment = Strings.Replace(strAktuellFBNameNWComment, "Title_other ", "Title_other [" + arrstrSeqFBName[(int)intFBNr] + "] ");
					}
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text5, Clear: false);
					}
					InfoZielDatei.WriteLine(text5);
					string xMLInfo = GetXMLInfo(ref node, "AttributeList/ProgrammingLanguage", "", -1);
					text4 = "ProgrammingLanguage:   " + xMLInfo;
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
					XmlNode node3 = node.SelectSingleNode("AttributeList").SelectSingleNode("NetworkSource");
					if (Operators.CompareString(xMLInfo, "LAD_CLASSIC", TextCompare: false) != 0)
					{
						text = ((Operators.CompareString(xMLInfo, "LAD", TextCompare: false) != 0) ? ".//nsAWL" : ".//nsKOP");
					}
					string xMLInfoNS = GetXMLInfoNS(ref OurNSmgr, ref node3, "", text + ":StatementList", "xmlns", 1);
					string xMLInfoNS2 = GetXMLInfoNS(ref OurNSmgr, ref node3, "", text + ":FlgNet", "xmlns", 1);
					text4 = "StatementList xmlns = " + xMLInfoNS;
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
					text4 = "FlgNet xmlns = " + xMLInfoNS2;
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
					text = ((Operators.CompareString(xMLInfoNS, strAddNamespaceNsAWL, TextCompare: false) != 0) ? ".//ns" : ".//nsAWL");
					num2 = 5L;
					string strMessageNo = "";
					blnSWCheck_PulseOMSync = false;
					switch (xMLInfo)
					{
					case "STL":
						num2 = (i + 1) * 1000 + 11;
						AwlCode_STL(AwlZielDatei, ref InfoZielDatei, ref ErrorZielDatei, ref Ourxml, ref OurNSmgr, ref node, text, arrstr_DBZugriffeFBAbsolut, arrstr_DBZugriffeFBSymb, arrstr_DBZugriffeFBSymbDBName, arrstr_DBZugriffeFBSymbVariableName, ref intZeigerDBZugriffeFB, ref arrstr_QV, strFBNrNWNr, ref strMessageNo, ref array4, text8, text10, ref strNWLabel, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, ref arrstrOperand, ref arrlngOperandInfo, (int)intFBNr, i + 1, "FB", ref arrstrSKVerweigung);
						num2 = (i + 1) * 1000 + 12;
						break;
					case "LAD":
						blnZuweisUswVorhanden = false;
						strFehlerTextKOPnichtUebersetzbar = "";
						strOperandLADAux = "L      0.0";
						num2 = (i + 1) * 1000 + 13;
						ReadXML_Network_LAD_CLASSIC(ref InfoZielDatei, ref ErrorZielDatei, ref Ourxml, ref OurNSmgr, ref node, ".//nsKOP", ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, strFBNrNWNr, ref arrstrOperand, ref arrlngOperandInfo, (int)intFBNr, i + 1, "FB");
						num2 = (i + 1) * 1000 + 14;
						if (Operators.CompareString(strFehlerTextKOPnichtUebersetzbar, "", TextCompare: false) == 0)
						{
							listAwlLines_LADClassic(ref InfoZielDatei, ref LogZielDatei, ref ErrorZielDatei, (int)intFBNr, i + 1, "FB");
							num2 = (i + 1) * 1000 + 15;
						}
						AwlCode_LADCLASSIC(ref AwlZielDatei, ref InfoZielDatei, ref ErrorZielDatei, arrstr_DBZugriffeFBAbsolut, arrstr_DBZugriffeFBSymb, arrstr_DBZugriffeFBSymbDBName, arrstr_DBZugriffeFBSymbVariableName, ref intZeigerDBZugriffeFB, ref arrstr_QV, strFBNrNWNr, ref strMessageNo, ref array4, text8, text10, ref strNWLabel, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, (int)intFBNr, i + 1, "FB", ref arrstrSKVerweigung);
						num2 = (i + 1) * 1000 + 16;
						break;
					}
					string[] array9 = new string[1001];
					int num12 = 1;
					xMLInfoNS = "";
					if (Operators.CompareString(Strings.Right(strFBNrTyp, 2), "MK", TextCompare: false) == 0 && Operators.CompareString(strMessageNo, "", TextCompare: false) != 0)
					{
						int num13 = Strings.Len(strMessageNo);
						for (k = 1; k <= num13; k++)
						{
							xMLInfoNS = Strings.Mid(strMessageNo, k, 1);
							string left = xMLInfoNS;
							if (Operators.CompareString(left, "0", TextCompare: false) >= 0 && Operators.CompareString(left, "9", TextCompare: false) <= 0)
							{
								array9[num12] += xMLInfoNS;
								array9[0] = Conversions.ToString(num12);
								continue;
							}
							num12++;
							if (num12 >= Information.UBound(array9))
							{
								array9 = (string[])Utils.CopyArray(array9, new string[Information.UBound(array9) + 10 + 1]);
							}
						}
						int num14 = Conversions.ToInteger(array9[0]);
						for (k = 1; k <= num14; k++)
						{
							num15 = Conversions.ToInteger(array9[k]);
							array[num15, 0]++;
							array[num15, array[num15, 0]] = num4;
							array2[num15, array[num15, 0]] = text8;
							array3[num15, array[num15, 0]] = text10;
						}
						strMessageNo = strMessageNo;
						if (num15 > num)
						{
							num = num15;
						}
					}
					if (Strings.Len(text10) > 6)
					{
						xMLInfoNS = text10;
						int num16 = ((Strings.Len(xMLInfoNS) > 9) ? Strings.InStr(text10, "Category_") : 0);
						int num17 = ((Strings.Len(xMLInfoNS) > 11) ? Strings.InStr(text10, "AlarmClass_") : 0);
						string @string = "";
						if ((num16 != 0) & (num17 != 0))
						{
							@string = ((num16 >= num17) ? "AlarmClass_" : "Category_");
						}
						if ((num16 != 0) & (num17 == 0))
						{
							@string = "Category_";
						}
						if ((num16 == 0) & (num17 != 0))
						{
							@string = "AlarmClass_";
						}
						if ((num16 == 0) & (num17 == 0))
						{
							@string = "Category_";
						}
						array5 = new string[21];
						array6 = new string[21];
						array7 = new string[21];
						array8 = new string[21];
						array8[0] = text10;
						xMLInfoNS = text10;
						string text11 = Conversions.ToString(Strings.Len(xMLInfoNS));
						int num18 = 1;
						do
						{
							text11 = Conversions.ToString(Strings.InStr(xMLInfoNS, "Title_"));
							array8[num18] = Strings.Mid(array8[num18 - 1], (int)Math.Round(Conversions.ToDouble(text11) + 6.0), (int)Math.Round((double)Strings.Len(array8[num18 - 1]) - Conversions.ToDouble(text11)));
							int num19;
							if (Conversions.ToDouble(text11) > 0.0)
							{
								if (num18 > 1)
								{
									num19 = Strings.InStr(array8[num18 - 1], "Title_");
									if (num19 > 3)
									{
										array5[num18 - 1] = "Title_" + Strings.Mid(array8[num18 - 1], 1, num19 - 3);
									}
									else
									{
										array5[num18 - 1] = "Title_" + Strings.Mid(array8[num18 - 1], 1, Strings.Len(array8[num18 - 1]));
									}
								}
								xMLInfoNS = Strings.Right(xMLInfoNS, (int)Math.Round((double)Strings.Len(xMLInfoNS) - Conversions.ToDouble(text11) - 5.0));
								num18++;
								continue;
							}
							num19 = Strings.InStr(array8[num18 - 1], @string);
							if (num19 > 3)
							{
								array5[num18 - 1] = "Title_" + Strings.Mid(array8[num18 - 1], 1, num19 - 3);
							}
							else
							{
								array5[num18 - 1] = "Title_" + Strings.Mid(array8[num18 - 1], 1, Strings.Len(array8[num18 - 1]));
							}
							break;
						}
						while (num18 <= 20);
						num20 = num18 - 1;
						if (num20 > 0)
						{
							int num21 = num20;
							for (num18 = 1; num18 <= num21; num18++)
							{
								xMLInfoNS = array5[num18];
								bool flag3 = false;
								xMLInfoNS2 = "";
								int num22 = Strings.Len(xMLInfoNS) - 1;
								int num23 = Strings.Len(xMLInfoNS);
								for (int j = num22; j <= num23; j++)
								{
									xMLInfoNS2 += Strings.Mid(xMLInfoNS, j, 1);
								}
								text11 = ((Operators.CompareString(xMLInfoNS2, "\r\n", TextCompare: false) != 0) ? Conversions.ToString(0) : Conversions.ToString(2));
								int num24 = (int)Math.Round((double)Strings.Len(xMLInfoNS) - Conversions.ToDouble(text11));
								for (int j = 7; j <= num24; j++)
								{
									if (!flag3)
									{
										if (Operators.CompareString(Strings.Mid(xMLInfoNS, j, 1), " ", TextCompare: false) == 0)
										{
											flag3 = true;
										}
										else
										{
											array6[num18] += Strings.Mid(xMLInfoNS, j, 1);
										}
									}
									else
									{
										array7[num18] += Strings.Mid(xMLInfoNS, j, 1);
									}
								}
								if (Operators.CompareString(arrstr_CSVInfoNW[0, 10], null, TextCompare: false) == 0)
								{
									arrstr_CSVInfoNW[0, 11] = array6[num18];
									arrstr_CSVInfoNW[0, 10] = "1";
								}
								else
								{
									flag3 = false;
									int num25 = num20;
									for (int j = 1; j <= num25; j++)
									{
										if (j > 9)
										{
											flag3 = true;
											break;
										}
										if (Operators.CompareString(arrstr_CSVInfoNW[0, 10 + j], array6[num18], TextCompare: false) == 0)
										{
											flag3 = true;
										}
									}
									if (!flag3)
									{
										if (Conversions.ToDouble(arrstr_CSVInfoNW[0, 10]) < 9.0)
										{
											arrstr_CSVInfoNW[0, Conversions.ToInteger(arrstr_CSVInfoNW[0, 10]) + 11] = array6[num18];
											arrstr_CSVInfoNW[0, 10] = Conversions.ToString(Conversions.ToInteger(arrstr_CSVInfoNW[0, 10]) + 1);
										}
										else
										{
											arrstr_CSVInfoNW[0, Conversions.ToInteger(arrstr_CSVInfoNW[0, 10]) + 11] = array6[num18];
										}
									}
								}
								int num26 = Conversions.ToInteger(arrstr_CSVInfoNW[0, 10]);
								for (int j = 1; j <= num26 && j <= 9; j++)
								{
									if (Operators.CompareString(arrstr_CSVInfoNW[0, 10 + j], array6[num18], TextCompare: false) == 0)
									{
										arrstr_CSVInfoNW[num4, 10 + j] = array7[num18];
										break;
									}
								}
							}
							int num27 = 0;
							int num28 = num20;
							for (num18 = 1; num18 <= num28; num18++)
							{
								if (Operators.CompareString(array6[num18], strPMCLanguage, TextCompare: false) == 0)
								{
									num27 = num18;
									break;
								}
							}
							int num29 = num20;
							for (num18 = 1; num18 <= num29 && Operators.CompareString(array6[num18], "english", TextCompare: false) != 0; num18++)
							{
							}
							if (num27 > 0)
							{
								arrstr_CSVInfoNW[num4, 6] = array7[num27];
							}
							else
							{
								arrstr_CSVInfoNW[num4, 6] = text8;
							}
						}
						else
						{
							arrstr_CSVInfoNW[num4, 6] = text8;
						}
					}
					else
					{
						arrstr_CSVInfoNW[num4, 6] = text8;
					}
					arrstr_CSVInfoNW[num4, 1] = Strings.Left(strFBNrTyp, 4);
					arrstr_CSVInfoNW[num4, 2] = Conversions.ToString(num4);
					if (Operators.CompareString(Strings.Right(strFBNrTyp, 2), "MK", TextCompare: false) == 0)
					{
						arrstr_CSVInfoNW[num4, 3] = strMessageNo;
						arrstr_CSVInfoNW[num4, 4] = strNWLabel;
					}
					else
					{
						arrstr_CSVInfoNW[num4, 3] = "";
						k = 1;
						do
						{
							if ((Operators.CompareString(array4[k, 1], strNWLabel, TextCompare: false) == 0) & (Operators.CompareString(array4[k, 1], null, TextCompare: false) != 0))
							{
								arrstr_CSVInfoNW[num4, 3] = Conversions.ToString(k);
								break;
							}
							k++;
						}
						while (k <= 255);
						arrstr_CSVInfoNW[num4, 4] = strNWLabel;
					}
					arrstr_CSVInfoNW[num4, 5] = text8;
					arrstr_CSVInfoNW[num4, 7] = text10;
					arrstr_CSVInfoNW[num4, 8] = "";
					arrstr_CSVInfoNW[num4, 9] = "";
					if (Strings.Len(text10) > 9)
					{
						xMLInfoNS = text10;
						text12 = "";
						int num16 = Strings.InStr(text10, "Category_");
						if ((num16 > 0) & (Strings.Len(text10) >= 10))
						{
							int num30 = num16 + 9;
							int num31 = Strings.Len(text10);
							for (int num18 = num30; num18 <= num31; num18++)
							{
								xMLInfoNS = Strings.Mid(text10, num18, 1);
								string left2 = xMLInfoNS;
								if (Operators.CompareString(left2, "0", TextCompare: false) < 0 || Operators.CompareString(left2, "9", TextCompare: false) > 0)
								{
									break;
								}
								text12 += xMLInfoNS;
							}
						}
						arrstr_CSVInfoNW[num4, 8] = text12;
						text13 = "";
						int num17 = Strings.InStr(text10, "AlarmClass_");
						if ((num17 > 0) & (Strings.Len(text10) >= 13))
						{
							text13 = "";
							int num32 = num17 + 11;
							int num33 = num17 + 12;
							for (int num18 = num32; num18 <= num33; num18++)
							{
								xMLInfoNS = Strings.Mid(text10, num18, 1);
								text13 += xMLInfoNS;
							}
						}
						arrstr_CSVInfoNW[num4, 9] = text13;
					}
					arrstr_CSVInfoNW[num4, 10] = "";
				}
				arrstr_Comment[(int)(intFBNr - 1000), 0] = text2;
				if (Operators.CompareString(Strings.Right(strFBNrTyp, 2), "SK", TextCompare: false) == 0)
				{
					k = 1;
					do
					{
						if (Strings.Len(array4[k, 3]) > 6)
						{
							string xMLInfoNS = array4[k, 3];
							int num16 = ((Strings.Len(xMLInfoNS) > 9) ? Strings.InStr(array4[k, 3], "Category_") : 0);
							int num17 = ((Strings.Len(xMLInfoNS) > 11) ? Strings.InStr(array4[k, 3], "AlarmClass_") : 0);
							string @string = "";
							if ((num16 != 0) & (num17 != 0))
							{
								@string = ((num16 >= num17) ? "AlarmClass_" : "Category_");
							}
							if ((num16 != 0) & (num17 == 0))
							{
								@string = "Category_";
							}
							if ((num16 == 0) & (num17 != 0))
							{
								@string = "AlarmClass_";
							}
							if ((num16 == 0) & (num17 == 0))
							{
								@string = "Category_";
							}
							array5 = new string[21];
							array6 = new string[21];
							array7 = new string[21];
							array8 = new string[21];
							array8[0] = array4[k, 3];
							xMLInfoNS = array4[k, 3];
							string text11 = Conversions.ToString(Strings.Len(xMLInfoNS));
							int num18 = 1;
							do
							{
								text11 = Conversions.ToString(Strings.InStr(xMLInfoNS, "Title_"));
								array8[num18] = Strings.Mid(array8[num18 - 1], (int)Math.Round(Conversions.ToDouble(text11) + 6.0), (int)Math.Round((double)Strings.Len(array8[num18 - 1]) - Conversions.ToDouble(text11)));
								int num19;
								if (Conversions.ToDouble(text11) > 0.0)
								{
									if (num18 > 1)
									{
										num19 = Strings.InStr(array8[num18 - 1], "Title_");
										if (num19 > 3)
										{
											array5[num18 - 1] = "Title_" + Strings.Mid(array8[num18 - 1], 1, num19 - 3);
										}
										else
										{
											array5[num18 - 1] = "Title_" + Strings.Mid(array8[num18 - 1], 1, Strings.Len(array8[num18 - 1]));
										}
									}
									xMLInfoNS = Strings.Right(xMLInfoNS, (int)Math.Round((double)Strings.Len(xMLInfoNS) - Conversions.ToDouble(text11) - 5.0));
									num18++;
									continue;
								}
								num19 = Strings.InStr(array8[num18 - 1], @string);
								if (num19 > 3)
								{
									array5[num18 - 1] = "Title_" + Strings.Mid(array8[num18 - 1], 1, num19 - 3);
								}
								else
								{
									array5[num18 - 1] = "Title_" + Strings.Mid(array8[num18 - 1], 1, Strings.Len(array8[num18 - 1]));
								}
								break;
							}
							while (num18 <= 20);
							num20 = num18 - 1;
							if (num20 > 0)
							{
								int num34 = num20;
								for (num18 = 1; num18 <= num34; num18++)
								{
									xMLInfoNS = array5[num18];
									bool flag3 = false;
									string xMLInfoNS2 = "";
									int num35 = Strings.Len(xMLInfoNS) - 1;
									int num36 = Strings.Len(xMLInfoNS);
									for (int j = num35; j <= num36; j++)
									{
										xMLInfoNS2 += Strings.Mid(xMLInfoNS, j, 1);
									}
									text11 = ((Operators.CompareString(xMLInfoNS2, "\r\n", TextCompare: false) != 0) ? Conversions.ToString(0) : Conversions.ToString(2));
									int num37 = (int)Math.Round((double)Strings.Len(xMLInfoNS) - Conversions.ToDouble(text11));
									for (int j = 7; j <= num37; j++)
									{
										if (!flag3)
										{
											if (Operators.CompareString(Strings.Mid(xMLInfoNS, j, 1), " ", TextCompare: false) == 0)
											{
												flag3 = true;
											}
											else
											{
												array6[num18] += Strings.Mid(xMLInfoNS, j, 1);
											}
										}
										else
										{
											array7[num18] += Strings.Mid(xMLInfoNS, j, 1);
										}
									}
								}
								int num27 = 0;
								int num38 = num20;
								for (num18 = 1; num18 <= num38; num18++)
								{
									if (Operators.CompareString(array6[num18], strPMCLanguage, TextCompare: false) == 0)
									{
										num27 = num18;
										break;
									}
								}
								int num39 = num20;
								for (num18 = 1; num18 <= num39 && Operators.CompareString(array6[num18], "english", TextCompare: false) != 0; num18++)
								{
								}
								if (num27 > 0)
								{
									arrstr_Comment[(int)(intFBNr - 1000), k] = array7[num27];
								}
								else
								{
									arrstr_Comment[(int)(intFBNr - 1000), k] = "#N " + array4[k, 2];
								}
							}
							else
							{
								arrstr_Comment[(int)(intFBNr - 1000), k] = "#N " + array4[k, 2];
							}
						}
						else
						{
							arrstr_Comment[(int)(intFBNr - 1000), k] = "#N " + array4[k, 2];
						}
						if (num20 > 0)
						{
							int num40 = num20;
							for (int num18 = 1; num18 <= num40; num18++)
							{
								if (Conversions.ToDouble(arrstr_CSVInfo[0, 10]) == 0.0)
								{
									arrstr_CSVInfo[0, 11] = array6[1];
									arrstr_CSVInfo[0, 10] = Conversions.ToString(1);
									continue;
								}
								bool flag3 = false;
								int j = 11;
								do
								{
									if (Operators.CompareString(arrstr_CSVInfo[0, j], array6[num18], TextCompare: false) == 0)
									{
										flag3 = true;
										break;
									}
									j++;
								}
								while (j <= 19);
								if (!flag3)
								{
									if (Conversions.ToDouble(arrstr_CSVInfo[0, 10]) < 9.0)
									{
										arrstr_CSVInfo[0, 10] = Conversions.ToString(Conversions.ToDouble(arrstr_CSVInfo[0, 10]) + 1.0);
										arrstr_CSVInfo[0, (int)Math.Round(Conversions.ToDouble(arrstr_CSVInfo[0, 10]) + 10.0)] = array6[num18];
									}
									else
									{
										arrstr_CSVInfo[0, (int)Math.Round(Conversions.ToDouble(arrstr_CSVInfo[0, 10]) + 10.0)] = array6[num18];
									}
								}
							}
						}
						if (Conversions.ToDouble(arrstr_CSVInfo[0, 10]) > 0.0)
						{
							int num41 = Conversions.ToInteger(arrstr_CSVInfo[0, 10]);
							for (int num18 = 1; num18 <= num41; num18++)
							{
								bool flag3 = false;
								int j = 1;
								do
								{
									if (Operators.CompareString(arrstr_CSVInfo[0, 10 + num18], array6[j], TextCompare: false) == 0)
									{
										flag3 = true;
										break;
									}
									j++;
								}
								while (j <= 9);
								if (flag3 && Conversions.ToDouble(arrstr_CSVInfo[0, 10]) <= 9.0)
								{
									arrstr_CSVInfo[k, 10 + num18] = array7[j];
								}
							}
						}
						arrstr_CSVInfo[k, 1] = Strings.Left(strFBNrTyp, 4);
						arrstr_CSVInfo[k, 2] = "";
						arrstr_CSVInfo[k, 3] = Conversions.ToString(k);
						arrstr_CSVInfo[k, 4] = array4[k, 1];
						arrstr_CSVInfo[k, 5] = array4[k, 2];
						arrstr_CSVInfo[k, 6] = arrstr_Comment[(int)(intFBNr - 1000), k];
						arrstr_CSVInfo[k, 7] = array4[k, 3];
						arrstr_CSVInfo[k, 8] = "1";
						arrstr_CSVInfo[k, 9] = "MF";
						arrstr_CSVInfo[k, 10] = "";
						if (Operators.CompareString(array4[k, 1], "", TextCompare: false) != 0)
						{
							arrstr_CSVInfo[0, 4] = Conversions.ToString(k);
						}
						k++;
					}
					while (k <= 255);
				}
				if (Operators.CompareString(Strings.Right(strFBNrTyp, 2), "MK", TextCompare: false) == 0)
				{
					arrstr_Category[(int)(intFBNr - 1000), 0, 0] = Conversions.ToString(num);
					for (k = num; k >= 1; k += -1)
					{
						if (Strings.Len(array3[k, 1]) > 9)
						{
							string xMLInfoNS = array3[k, 1];
							text12 = "0";
							int num16 = Strings.InStr(array3[k, 1], "Category_");
							int num18;
							if ((num16 > 0) & (Strings.Len(array3[k, 1]) >= 10))
							{
								int num42 = num16 + 9;
								int num43 = Strings.Len(array3[k, 1]);
								for (num18 = num42; num18 <= num43; num18++)
								{
									xMLInfoNS = Strings.Mid(array3[k, 1], num18, 1);
									string left3 = xMLInfoNS;
									if (Operators.CompareString(left3, "0", TextCompare: false) < 0 || Operators.CompareString(left3, "9", TextCompare: false) > 0)
									{
										break;
									}
									text12 += xMLInfoNS;
								}
							}
							arrstr_Category[(int)(intFBNr - 1000), k, 0] = text12;
							text13 = "  ";
							int num17 = Strings.InStr(array3[k, 1], "AlarmClass_");
							if ((num17 > 0) & (Strings.Len(array3[k, 1]) >= 13))
							{
								text13 = "";
								int num44 = num17 + 11;
								int num45 = num17 + 12;
								for (num18 = num44; num18 <= num45; num18++)
								{
									xMLInfoNS = Strings.Mid(array3[k, 1], num18, 1);
									text13 += xMLInfoNS;
								}
							}
							arrstr_Category[(int)(intFBNr - 1000), 0, k] = text13;
							string @string = "";
							if ((num16 != 0) & (num17 != 0))
							{
								@string = ((num16 >= num17) ? "AlarmClass_" : "Category_");
							}
							if ((num16 != 0) & (num17 == 0))
							{
								@string = "Category_";
							}
							if ((num16 == 0) & (num17 != 0))
							{
								@string = "AlarmClass_";
							}
							if ((num16 == 0) & (num17 == 0))
							{
								@string = "Category_";
							}
							array5 = new string[21];
							array6 = new string[21];
							array7 = new string[21];
							array8 = new string[21];
							array8[0] = array3[k, 1];
							xMLInfoNS = array3[k, 1];
							string text11 = Conversions.ToString(Strings.Len(xMLInfoNS));
							num18 = 1;
							do
							{
								text11 = Conversions.ToString(Strings.InStr(xMLInfoNS, "Title_"));
								array8[num18] = Strings.Mid(array8[num18 - 1], (int)Math.Round(Conversions.ToDouble(text11) + 6.0), (int)Math.Round((double)Strings.Len(array8[num18 - 1]) - Conversions.ToDouble(text11)));
								int num19;
								if (Conversions.ToDouble(text11) > 0.0)
								{
									if (num18 > 1)
									{
										num19 = Strings.InStr(array8[num18 - 1], "Title_");
										if (num19 > 3)
										{
											array5[num18 - 1] = "Title_" + Strings.Mid(array8[num18 - 1], 1, num19 - 3);
										}
										else
										{
											array5[num18 - 1] = "Title_" + Strings.Mid(array8[num18 - 1], 1, Strings.Len(array8[num18 - 1]));
										}
										array5[num18 - 1] = "Title_" + Strings.Mid(array8[num18 - 1], 1, num19 - 3);
									}
									xMLInfoNS = Strings.Right(xMLInfoNS, (int)Math.Round((double)Strings.Len(xMLInfoNS) - Conversions.ToDouble(text11) - 5.0));
									num18++;
									continue;
								}
								num19 = Strings.InStr(array8[num18 - 1], @string);
								if (num19 > 3)
								{
									array5[num18 - 1] = "Title_" + Strings.Mid(array8[num18 - 1], 1, num19 - 3);
								}
								else
								{
									array5[num18 - 1] = "Title_" + Strings.Mid(array8[num18 - 1], 1, Strings.Len(array8[num18 - 1]));
								}
								break;
							}
							while (num18 <= 20);
							num20 = num18 - 1;
							if (num20 > 0)
							{
								int num46 = num20;
								for (num18 = 1; num18 <= num46; num18++)
								{
									xMLInfoNS = array5[num18];
									bool flag3 = false;
									string xMLInfoNS2 = "";
									int num47 = Strings.Len(xMLInfoNS) - 1;
									int num48 = Strings.Len(xMLInfoNS);
									for (int j = num47; j <= num48; j++)
									{
										xMLInfoNS2 += Strings.Mid(xMLInfoNS, j, 1);
									}
									text11 = ((Operators.CompareString(xMLInfoNS2, "\r\n", TextCompare: false) != 0) ? Conversions.ToString(0) : Conversions.ToString(2));
									int num49 = (int)Math.Round((double)Strings.Len(xMLInfoNS) - Conversions.ToDouble(text11));
									for (int j = 7; j <= num49; j++)
									{
										if (!flag3)
										{
											if (Operators.CompareString(Strings.Mid(xMLInfoNS, j, 1), " ", TextCompare: false) == 0)
											{
												flag3 = true;
											}
											else
											{
												array6[num18] += Strings.Mid(xMLInfoNS, j, 1);
											}
										}
										else
										{
											array7[num18] += Strings.Mid(xMLInfoNS, j, 1);
										}
									}
									array6[num18] = array6[num18].ToLower();
								}
								int num27 = 0;
								int num50 = num20;
								for (num18 = 1; num18 <= num50; num18++)
								{
									if (Operators.CompareString(array6[num18], strPMCLanguage, TextCompare: false) == 0)
									{
										num27 = num18;
										break;
									}
								}
								int num51 = num20;
								for (num18 = 1; num18 <= num51 && Operators.CompareString(array6[num18], "english", TextCompare: false) != 0; num18++)
								{
								}
								if (num27 > 0)
								{
									arrstr_Comment[(int)(intFBNr - 1000), k] = array7[num27];
								}
								else
								{
									arrstr_Comment[(int)(intFBNr - 1000), k] = "#N " + array2[k, 1];
								}
							}
							else
							{
								arrstr_Comment[(int)(intFBNr - 1000), k] = "#N " + array2[k, 1];
							}
						}
						else if (Strings.Len(array2[k, 1]) > 0)
						{
							arrstr_Comment[(int)(intFBNr - 1000), k] = "#N " + array2[k, 1];
						}
						if (num20 > 0)
						{
							int num52 = num20;
							for (int num18 = 1; num18 <= num52; num18++)
							{
								if (Conversions.ToDouble(arrstr_CSVInfo[0, 10]) == 0.0)
								{
									arrstr_CSVInfo[0, 11] = array6[1];
									arrstr_CSVInfo[0, 10] = Conversions.ToString(1);
									continue;
								}
								bool flag3 = false;
								int j = 11;
								do
								{
									if (Operators.CompareString(arrstr_CSVInfo[0, j], array6[num18], TextCompare: false) == 0)
									{
										flag3 = true;
										break;
									}
									j++;
								}
								while (j <= 19);
								if (!flag3)
								{
									if (Conversions.ToDouble(arrstr_CSVInfo[0, 10]) < 9.0)
									{
										arrstr_CSVInfo[0, 10] = Conversions.ToString(Conversions.ToDouble(arrstr_CSVInfo[0, 10]) + 1.0);
										arrstr_CSVInfo[0, (int)Math.Round(Conversions.ToDouble(arrstr_CSVInfo[0, 10]) + 10.0)] = array6[num18];
									}
									else
									{
										arrstr_CSVInfo[0, (int)Math.Round(Conversions.ToDouble(arrstr_CSVInfo[0, 10]) + 10.0)] = array6[num18];
									}
								}
							}
						}
						if (Conversions.ToDouble(arrstr_CSVInfo[0, 10]) > 0.0)
						{
							int num53 = Conversions.ToInteger(arrstr_CSVInfo[0, 10]);
							for (int num18 = 1; num18 <= num53; num18++)
							{
								bool flag3 = false;
								int j = 1;
								do
								{
									if (Operators.CompareString(arrstr_CSVInfo[0, 10 + num18], array6[j], TextCompare: false) == 0)
									{
										flag3 = true;
										break;
									}
									j++;
								}
								while (j <= 9);
								if (flag3 && Conversions.ToDouble(arrstr_CSVInfo[0, 10]) < 9.0)
								{
									arrstr_CSVInfo[k, 10 + num18] = array7[j];
								}
							}
						}
						if (Operators.CompareString(text13, "  ", TextCompare: false) == 0)
						{
							if (Operators.CompareString(text12, "07", TextCompare: false) != 0)
							{
								text13 = ((Operators.CompareString(text12, "08", TextCompare: false) != 0) ? "MF" : "MS");
							}
							else
							{
								text13 = "MW";
							}
						}
						arrstr_CSVInfo[k, 1] = Strings.Left(strFBNrTyp, 4);
						arrstr_CSVInfo[k, 2] = Conversions.ToString(array[k, 1]);
						arrstr_CSVInfo[k, 3] = Conversions.ToString(k);
						arrstr_CSVInfo[k, 5] = array2[k, 1];
						arrstr_CSVInfo[k, 6] = arrstr_Comment[(int)(intFBNr - 1000), k];
						arrstr_CSVInfo[k, 7] = array3[k, 1];
						arrstr_CSVInfo[k, 8] = text12;
						arrstr_CSVInfo[k, 9] = text13;
						arrstr_CSVInfo[k, 10] = "";
						arrstr_CSVInfo[0, 4] = Conversions.ToString(num);
					}
				}
				num2 = 21L;
				text7 = "END_FUNCTION_BLOCK";
				AwlZielDatei.WriteLine(text7);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text7, ref arrstrSKVerweigung);
				num2 = 22L;
				bool flag4 = false;
				bool flag5 = false;
				k = 0;
				do
				{
					if (array[k, 0] > 1)
					{
						if (!flag4)
						{
							string value2 = " ";
							LogZielDatei.WriteLine(value2);
							value2 = "================================================================================================";
							LogZielDatei.WriteLine(value2);
							value2 = "FB" + Conversions.ToString(intFBNr) + " " + text2;
							LogZielDatei.WriteLine(value2);
							flag4 = true;
						}
						if (flag5)
						{
							string value2 = " ";
							LogZielDatei.WriteLine(value2);
							value2 = "------------------------------------------------------------------------------------------------";
							LogZielDatei.WriteLine(value2);
						}
						int num54 = array[k, 0];
						for (int l = 1; l <= num54; l++)
						{
							string value2 = " ";
							LogZielDatei.WriteLine(value2);
							value2 = "Network " + Conversions.ToString(array[k, l]) + ":   " + array2[k, l];
							LogZielDatei.WriteLine(value2);
							value2 = array3[k, l];
							LogZielDatei.WriteLine(value2);
							value2 = "Multiple programmed   #message.no_" + Conversions.ToString(k);
							LogZielDatei.WriteLine(value2);
							flag5 = true;
						}
					}
					k++;
				}
				while (k <= 512);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text4 = "Error 201," + Conversions.ToString(num2) + "," + Conversions.ToString(intFBNr) + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text4, Clear: false);
				}
				GUI.AddListBoxStatus(text4, Clear: false);
				InfoZielDatei.WriteLine(text4);
				string value2 = "-----------------------------------------------------";
				InfoZielDatei.WriteLine(value2);
				value2 = text4;
				InfoZielDatei.WriteLine(value2);
				string text7 = "END_FUNCTION_BLOCK";
				AwlZielDatei.WriteLine(text7);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text7, ref arrstrSKVerweigung);
				num2 = 22L;
				result = Conversions.ToString(Value: false);
				ProjectData.ClearProjectError();
				goto IL_3877;
			}
			result = Conversions.ToString(Value: true);
			goto IL_3877;
		}
		IL_3877:
		return result;
	}

	public string UDTKeywords(ref StreamWriter InfoZielDatei, string strQuellXML, ref string[] arg_arrstr_KeyWords)
	{
		XmlDocument xmlDocument = new XmlDocument();
		Conversions.ToString(DateAndTime.Now);
		blnDetailausgabe = GUI.cbExtOutput.Checked;
		blnStatusausgabe = GUI.cbExtOutput.Checked;
		long num = 0L;
		string result;
		checked
		{
			try
			{
				xmlDocument.Load(strQuellXML);
				num = 1L;
				XmlNamespaceManager ns = new XmlNamespaceManager(xmlDocument.NameTable);
				ns.AddNamespace("ns", "");
				ns.AddNamespace("nsAWL", strAddNamespaceNsAWL);
				ns.AddNamespace("nsKOP", strAddNamespaceNsKOP);
				ns.AddNamespace("nsIF", strAddNamespaceNsIF);
				num = 2L;
				XmlNode node = xmlDocument.DocumentElement.SelectNodes(".//SW.Types.PlcStruct/AttributeList")[0];
				GetXMLInfo(ref node, "Name", "", -1);
				bool flag = false;
				bool flag2 = false;
				string xMLInfo = GetXMLInfo(ref node, "Name", "", -1);
				if (Operators.CompareString(xMLInfo, arg_arrstr_KeyWords[1], TextCompare: false) == 0)
				{
					Conversions.ToInteger("998");
					flag = true;
				}
				else if (Operators.CompareString(xMLInfo, arg_arrstr_KeyWords[2], TextCompare: false) == 0)
				{
					Conversions.ToInteger("999");
					flag2 = true;
				}
				else
				{
					Conversions.ToInteger("0");
				}
				if (flag | flag2)
				{
					string text = ".//nsIF";
					XmlNodeList xmlNodeList = node.SelectNodes("Interface", ns)[0].SelectNodes(text + ":Sections", ns);
					_ = xmlNodeList.Count;
					XmlNode node2 = xmlNodeList[0];
					XmlNodeList xmlNodeList2 = node2.SelectNodes(text + ":Section", ns);
					_ = xmlNodeList2.Count;
					int num2 = xmlNodeList2.Count - 1;
					for (int i = 0; i <= num2; i++)
					{
						XmlNode node3 = xmlNodeList2[i];
						if (Operators.CompareString(GetXMLInfoNS(ref ns, ref node2, "", text + ":Section", "Name", i + 1), "None", TextCompare: false) != 0)
						{
							continue;
						}
						int num3 = Conversions.ToInteger(GetXMLInfoNS(ref ns, ref node3, "", text + ":Member", "", 0));
						node3.SelectNodes(text + ":Section", ns);
						int num4 = num3;
						for (int j = 1; j <= num4; j++)
						{
							XmlNode node4 = node3.SelectNodes(text + ":Member", ns)[j - 1];
							string xMLInfoNS = GetXMLInfoNS(ref ns, ref node3, "", text + ":Member", "Name", j);
							string xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node3, "", text + ":Member", "Datatype", j);
							string xMLInfoNS3 = GetXMLInfoNS(ref ns, ref node4, text + ":Comment", text + ":MultiLanguageText", "Lang", -1);
							if (Operators.CompareString(xMLInfoNS3, "", TextCompare: false) != 0)
							{
								_ = "  " + xMLInfoNS + " : " + xMLInfoNS2 + ";  //" + xMLInfoNS3;
							}
							else
							{
								_ = "  " + xMLInfoNS + " : " + xMLInfoNS2 + "; ";
							}
							if (flag2)
							{
								switch (j)
								{
								case 12:
									arg_arrstr_KeyWords[3] = xMLInfoNS;
									break;
								case 29:
									arg_arrstr_KeyWords[19] = xMLInfoNS;
									break;
								case 38:
									arg_arrstr_KeyWords[13] = xMLInfoNS;
									break;
								case 39:
									arg_arrstr_KeyWords[14] = xMLInfoNS;
									break;
								case 40:
									arg_arrstr_KeyWords[15] = xMLInfoNS;
									break;
								case 41:
									arg_arrstr_KeyWords[21] = xMLInfoNS;
									break;
								case 43:
									arg_arrstr_KeyWords[16] = xMLInfoNS;
									break;
								case 44:
									arg_arrstr_KeyWords[17] = xMLInfoNS;
									break;
								case 45:
									arg_arrstr_KeyWords[4] = xMLInfoNS;
									break;
								case 46:
									arg_arrstr_KeyWords[5] = xMLInfoNS;
									break;
								case 47:
									arg_arrstr_KeyWords[6] = xMLInfoNS;
									break;
								case 48:
									arg_arrstr_KeyWords[7] = xMLInfoNS;
									break;
								case 49:
									arg_arrstr_KeyWords[18] = xMLInfoNS;
									break;
								case 25:
									arg_arrstr_KeyWords[22] = xMLInfoNS;
									break;
								case 28:
									arg_arrstr_KeyWords[23] = xMLInfoNS;
									break;
								}
							}
						}
					}
					num = 21L;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text2 = "Error: 261," + Conversions.ToString(num) + "," + Conversions.ToString(intFBNr) + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text2, Clear: false);
				}
				GUI.AddListBoxStatus(text2, Clear: false);
				InfoZielDatei.WriteLine(text2);
				result = Conversions.ToString(Value: false);
				ProjectData.ClearProjectError();
				goto IL_04e8;
			}
			result = Conversions.ToString(Value: true);
			goto IL_04e8;
		}
		IL_04e8:
		return result;
	}

	public string UDTXML2AWL(StreamWriter AwlZielDatei, StreamWriter AwlZielDateiSeq, ref StreamWriter InfoZielDatei, string strQuellXML, ref string[] arg_arrstr_KeyWords, ref string[] arg_arrstrUDT998Name, ref string[] arg_arrstrUDT998DataTyp, ref long[] arg_arrlngUDT998Byte, ref string[] arg_arrstrUDT999Name, ref string[] arg_arrstrUDT999DataTyp, ref long[] arg_arrlngUDT999Byte)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string text = Conversions.ToString(DateAndTime.Now);
		blnDetailausgabe = GUI.cbExtOutput.Checked;
		blnStatusausgabe = GUI.cbExtOutput.Checked;
		long num = 0L;
		string result;
		checked
		{
			try
			{
				xmlDocument.Load(strQuellXML);
				num = 1L;
				XmlNamespaceManager ns = new XmlNamespaceManager(xmlDocument.NameTable);
				ns.AddNamespace("ns", "");
				ns.AddNamespace("nsAWL", strAddNamespaceNsAWL);
				ns.AddNamespace("nsKOP", strAddNamespaceNsKOP);
				ns.AddNamespace("nsIF", strAddNamespaceNsIF);
				num = 2L;
				XmlNode node = xmlDocument.DocumentElement.SelectNodes(".//SW.Types.PlcStruct/AttributeList")[0];
				string xMLInfo = GetXMLInfo(ref node, "Name", "", -1);
				bool flag = false;
				bool flag2 = false;
				string xMLInfo2 = GetXMLInfo(ref node, "Name", "", -1);
				int num2;
				if (Operators.CompareString(xMLInfo2, arg_arrstr_KeyWords[1], TextCompare: false) == 0)
				{
					num2 = Conversions.ToInteger("998");
					flag = true;
				}
				else if (Operators.CompareString(xMLInfo2, arg_arrstr_KeyWords[2], TextCompare: false) == 0)
				{
					num2 = Conversions.ToInteger("999");
					flag2 = true;
				}
				else
				{
					num2 = Conversions.ToInteger("0");
				}
				if (flag | flag2)
				{
					string text2 = " ";
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text2, Clear: false);
					}
					InfoZielDatei.WriteLine(text2);
					text2 = "TYPE UDT " + Conversions.ToString(num2);
					AwlZielDatei.WriteLine(text2);
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text2, Clear: false);
					}
					InfoZielDatei.WriteLine(text2);
					AwlZielDatei.WriteLine("{ S7_language := '9(1) Englisch (USA)  " + text + "' }");
					AwlZielDatei.WriteLine("AUTHOR : SICAR");
					AwlZielDatei.WriteLine("FAMILY : SEQ_DIAG");
					AwlZielDatei.WriteLine("NAME : Message");
					AwlZielDatei.WriteLine("VERSION : 1.0");
					AwlZielDatei.WriteLine(" ");
					AwlZielDatei.WriteLine(" ");
					AwlZielDatei.WriteLine("STRUCT");
					string text3 = ".//nsIF";
					XmlNodeList xmlNodeList = node.SelectNodes("Interface", ns)[0].SelectNodes(text3 + ":Sections", ns);
					int count = xmlNodeList.Count;
					XmlNode node2 = xmlNodeList[0];
					XmlNodeList xmlNodeList2 = node2.SelectNodes(text3 + ":Section", ns);
					count = xmlNodeList2.Count;
					int num3 = xmlNodeList2.Count - 1;
					for (int i = 0; i <= num3; i++)
					{
						XmlNode node3 = xmlNodeList2[i];
						if (Operators.CompareString(GetXMLInfoNS(ref ns, ref node2, "", text3 + ":Section", "Name", i + 1), "None", TextCompare: false) != 0)
						{
							continue;
						}
						int num4 = Conversions.ToInteger(GetXMLInfoNS(ref ns, ref node3, "", text3 + ":Member", "", 0));
						long num5 = 0L;
						if (flag)
						{
							arg_arrstrUDT998Name = new string[num4 + 1];
							arg_arrstrUDT998DataTyp = new string[num4 + 1];
							arg_arrlngUDT998Byte = new long[num4 + 1];
						}
						if (flag2)
						{
							arg_arrstrUDT999Name = new string[num4 + 1];
							arg_arrstrUDT999DataTyp = new string[num4 + 1];
							arg_arrlngUDT999Byte = new long[num4 + 1];
						}
						int[] array = new int[num4 + 1];
						int[] array2 = new int[num4 + 1];
						int[] array3 = new int[num4 + 1];
						int[] array4 = new int[num4 + 1];
						node3.SelectNodes(text3 + ":Section", ns);
						int num6 = num4;
						for (int j = 1; j <= num6; j++)
						{
							XmlNode node4 = node3.SelectNodes(text3 + ":Member", ns)[j - 1];
							string xMLInfoNS = GetXMLInfoNS(ref ns, ref node3, "", text3 + ":Member", "Name", j);
							string text4 = GetXMLInfoNS(ref ns, ref node3, "", text3 + ":Member", "Datatype", j);
							string xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node4, text3 + ":Comment", text3 + ":MultiLanguageText", "Lang", -1);
							text2 = ((Operators.CompareString(xMLInfoNS2, "", TextCompare: false) == 0) ? ("  " + xMLInfoNS + " : " + text4 + "; ") : ("  " + xMLInfoNS + " : " + text4 + ";  //" + xMLInfoNS2));
							num5++;
							string text5 = ((Operators.CompareString(Strings.Left(text4, 5), "Array", TextCompare: false) != 0) ? text4 : "Array");
							if (flag)
							{
								switch (text5)
								{
								case "Bool":
									array2[(int)num5] = array4[(int)(num5 - 1)];
									array[(int)num5] = array3[(int)(num5 - 1)];
									array4[(int)num5] = array2[(int)num5] + 1;
									if (array4[(int)num5] >= 8)
									{
										array4[(int)num5] = 0;
										array3[(int)num5] = array[(int)num5] + 1;
									}
									else
									{
										array3[(int)num5] = array[(int)num5];
									}
									arg_arrstrUDT998Name[(int)num5] = xMLInfoNS;
									arg_arrstrUDT998DataTyp[(int)num5] = text4;
									arg_arrlngUDT998Byte[(int)num5] = array[(int)num5];
									break;
								case "Byte":
								case "Char":
								case "SInt":
								case "USInt":
									array2[(int)num5] = 0;
									array[(int)num5] = array3[(int)(num5 - 1)];
									array4[(int)num5] = 0;
									array3[(int)num5] = array[(int)num5] + 1;
									arg_arrstrUDT998Name[(int)num5] = xMLInfoNS;
									arg_arrstrUDT998DataTyp[(int)num5] = text4;
									arg_arrlngUDT998Byte[(int)num5] = array[(int)num5];
									break;
								case "Word":
								case "Int":
								case "UInt":
								case "S5Time":
									if (unchecked(array3[checked((int)(num5 - 1))] % 2) == 0)
									{
										array2[(int)num5] = 0;
										array[(int)num5] = array3[(int)(num5 - 1)];
										array4[(int)num5] = 0;
										array3[(int)num5] = array[(int)num5] + 2;
									}
									else
									{
										array2[(int)num5] = 0;
										array[(int)num5] = array3[(int)(num5 - 1)] + 1;
										array4[(int)num5] = 0;
										array3[(int)num5] = array[(int)num5] + 2;
									}
									arg_arrstrUDT998Name[(int)num5] = xMLInfoNS;
									arg_arrstrUDT998DataTyp[(int)num5] = text4;
									arg_arrlngUDT998Byte[(int)num5] = array[(int)num5];
									break;
								case "Array":
								{
									bool flag3 = false;
									bool flag4 = false;
									xMLInfo = "";
									string text6 = "";
									string text7 = "";
									int num7 = Strings.Len(text4);
									for (int k = 6; k <= num7; k++)
									{
										xMLInfo = Strings.Mid(text4, k, 1);
										if (flag3 & !flag4)
										{
											string left = xMLInfo;
											if (Operators.CompareString(left, "0", TextCompare: false) >= 0 && Operators.CompareString(left, "9", TextCompare: false) <= 0)
											{
												text6 += xMLInfo;
											}
											else
											{
												flag4 = true;
											}
										}
										if (flag3 & flag4)
										{
											string left2 = xMLInfo;
											if (Operators.CompareString(left2, "0", TextCompare: false) >= 0 && Operators.CompareString(left2, "9", TextCompare: false) <= 0)
											{
												text7 += xMLInfo;
											}
											else if (Operators.CompareString(left2, ".", TextCompare: false) != 0)
											{
												break;
											}
										}
										if (Operators.CompareString(xMLInfo, "[", TextCompare: false) == 0)
										{
											flag3 = true;
										}
									}
									long num8 = (long)Math.Round(Conversion.Val(text6));
									long num9 = (long)Math.Round(Conversion.Val(text7));
									count = Strings.InStr(text4, "] of ");
									text4 = text4;
									string text8 = "";
									int num10 = count + 5;
									int num11 = Strings.Len(text4);
									for (int k = num10; k <= num11; k++)
									{
										xMLInfo = Strings.Mid(text4, k, 1);
										text8 += xMLInfo;
									}
									long num12 = num9 - num8;
									count = Information.UBound(arg_arrstrUDT998Name);
									arg_arrstrUDT998Name = (string[])Utils.CopyArray(arg_arrstrUDT998Name, new string[(int)(count + num12 + 1) + 1]);
									arg_arrstrUDT998DataTyp = (string[])Utils.CopyArray(arg_arrstrUDT998DataTyp, new string[(int)(count + num12 + 1) + 1]);
									arg_arrlngUDT998Byte = (long[])Utils.CopyArray(arg_arrlngUDT998Byte, new long[(int)(count + num12 + 1) + 1]);
									array = (int[])Utils.CopyArray(array, new int[(int)(count + num12 + 1) + 1]);
									array2 = (int[])Utils.CopyArray(array2, new int[(int)(count + num12 + 1) + 1]);
									array3 = (int[])Utils.CopyArray(array3, new int[(int)(count + num12 + 1) + 1]);
									array4 = (int[])Utils.CopyArray(array4, new int[(int)(count + num12 + 1) + 1]);
									count = Information.UBound(arg_arrstrUDT998Name);
									if (num8 > num9)
									{
										break;
									}
									num5--;
									int num13 = (int)num8;
									int num14 = (int)num9;
									for (int k = num13; k <= num14; k++)
									{
										num5++;
										switch (text8)
										{
										case "Bool":
											array2[(int)num5] = array4[(int)(num5 - 1)];
											array[(int)num5] = array3[(int)(num5 - 1)];
											array4[(int)num5] = array2[(int)num5] + 1;
											if (array4[(int)num5] >= 8)
											{
												array4[(int)num5] = 0;
												array3[(int)num5] = array[(int)num5] + 1;
											}
											else
											{
												array3[(int)num5] = array[(int)num5];
											}
											arg_arrstrUDT998Name[(int)num5] = xMLInfoNS + "[" + Conversions.ToString(k) + "]";
											arg_arrstrUDT998DataTyp[(int)num5] = text4;
											arg_arrlngUDT998Byte[(int)num5] = array[(int)num5];
											break;
										case "Byte":
										case "Char":
										case "SInt":
										case "USInt":
											array2[(int)num5] = 0;
											array[(int)num5] = array3[(int)(num5 - 1)];
											array4[(int)num5] = 0;
											array3[(int)num5] = array[(int)num5] + 1;
											arg_arrstrUDT998Name[(int)num5] = xMLInfoNS + "[" + Conversions.ToString(k) + "]";
											arg_arrstrUDT998DataTyp[(int)num5] = text4;
											arg_arrlngUDT998Byte[(int)num5] = array[(int)num5];
											break;
										case "Word":
										case "Int":
										case "UInt":
										case "S5Time":
											if (unchecked(array3[checked((int)(num5 - 1))] % 2) == 0)
											{
												array2[(int)num5] = 0;
												array[(int)num5] = array3[(int)(num5 - 1)];
												array4[(int)num5] = 0;
												array3[(int)num5] = array[(int)num5] + 2;
											}
											else
											{
												array2[(int)num5] = 0;
												array[(int)num5] = array3[(int)(num5 - 1)] + 1;
												array4[(int)num5] = 0;
												array3[(int)num5] = array[(int)num5] + 2;
											}
											arg_arrstrUDT998Name[(int)num5] = xMLInfoNS + "[" + Conversions.ToString(k) + "]";
											arg_arrstrUDT998DataTyp[(int)num5] = text4;
											arg_arrlngUDT998Byte[(int)num5] = array[(int)num5];
											break;
										default:
											if (unchecked(array3[checked((int)(num5 - 1))] % 2) == 0)
											{
												array2[(int)num5] = 0;
												array[(int)num5] = array3[(int)(num5 - 1)];
												array4[(int)num5] = 0;
												array3[(int)num5] = array[(int)num5] + 4;
											}
											else
											{
												array2[(int)num5] = 0;
												array[(int)num5] = array3[(int)(num5 - 1)] + 1;
												array4[(int)num5] = 0;
												array3[(int)num5] = array[(int)num5] + 4;
											}
											arg_arrstrUDT998Name[(int)num5] = xMLInfoNS + "[" + Conversions.ToString(k) + "]";
											arg_arrstrUDT998DataTyp[(int)num5] = text4;
											arg_arrlngUDT998Byte[(int)num5] = array[(int)num5];
											break;
										}
									}
									if (unchecked(array3[checked((int)num5)] % 2) == 0)
									{
										array4[(int)num5] = 0;
										break;
									}
									array4[(int)num5] = 0;
									array3[(int)num5] = array[(int)num5] + 1;
									break;
								}
								default:
									if (unchecked(array3[checked((int)(num5 - 1))] % 2) == 0)
									{
										array2[(int)num5] = 0;
										array[(int)num5] = array3[(int)(num5 - 1)];
										array4[(int)num5] = 0;
										array3[(int)num5] = array[(int)num5] + 4;
									}
									else
									{
										array2[(int)num5] = 0;
										array[(int)num5] = array3[(int)(num5 - 1)] + 1;
										array4[(int)num5] = 0;
										array3[(int)num5] = array[(int)num5] + 4;
									}
									arg_arrstrUDT998Name[(int)num5] = xMLInfoNS;
									arg_arrstrUDT998DataTyp[(int)num5] = text4;
									arg_arrlngUDT998Byte[(int)num5] = array[(int)num5];
									break;
								}
							}
							if (flag2)
							{
								switch (text5)
								{
								case "Bool":
									array2[(int)num5] = array4[(int)(num5 - 1)];
									array[(int)num5] = array3[(int)(num5 - 1)];
									array4[(int)num5] = array2[(int)num5] + 1;
									if (array4[(int)num5] >= 8)
									{
										array4[(int)num5] = 0;
										array3[(int)num5] = array[(int)num5] + 1;
									}
									else
									{
										array3[(int)num5] = array[(int)num5];
									}
									arg_arrstrUDT999Name[(int)num5] = xMLInfoNS;
									arg_arrstrUDT999DataTyp[(int)num5] = text4;
									arg_arrlngUDT999Byte[(int)num5] = array[(int)num5];
									if ((array[(int)num5] == 34) & (array2[(int)num5] == 7))
									{
										arg_arrstr_KeyWords[20] = xMLInfoNS;
									}
									if ((array[(int)num5] == 31) & (array2[(int)num5] == 1))
									{
										arg_arrstr_KeyWords[26] = xMLInfoNS;
									}
									break;
								case "Byte":
								case "Char":
								case "SInt":
								case "USInt":
									array2[(int)num5] = 0;
									array[(int)num5] = array3[(int)(num5 - 1)];
									array4[(int)num5] = 0;
									array3[(int)num5] = array[(int)num5] + 1;
									arg_arrstrUDT999Name[(int)num5] = xMLInfoNS;
									arg_arrstrUDT999DataTyp[(int)num5] = text4;
									arg_arrlngUDT999Byte[(int)num5] = array[(int)num5];
									break;
								case "Word":
								case "Int":
								case "UInt":
								case "S5Time":
									if (unchecked(array3[checked((int)(num5 - 1))] % 2) == 0)
									{
										array2[(int)num5] = 0;
										array[(int)num5] = array3[(int)(num5 - 1)];
										array4[(int)num5] = 0;
										array3[(int)num5] = array[(int)num5] + 2;
									}
									else
									{
										array2[(int)num5] = 0;
										array[(int)num5] = array3[(int)(num5 - 1)] + 1;
										array4[(int)num5] = 0;
										array3[(int)num5] = array[(int)num5] + 2;
									}
									arg_arrstrUDT999Name[(int)num5] = xMLInfoNS;
									arg_arrstrUDT999DataTyp[(int)num5] = text4;
									arg_arrlngUDT999Byte[(int)num5] = array[(int)num5];
									break;
								case "Array":
								{
									bool flag3 = false;
									bool flag4 = false;
									xMLInfo = "";
									string text6 = "";
									string text7 = "";
									int num15 = Strings.Len(text4);
									for (int k = 6; k <= num15; k++)
									{
										xMLInfo = Strings.Mid(text4, k, 1);
										if (flag3 & !flag4)
										{
											string left3 = xMLInfo;
											if (Operators.CompareString(left3, "0", TextCompare: false) >= 0 && Operators.CompareString(left3, "9", TextCompare: false) <= 0)
											{
												text6 += xMLInfo;
											}
											else
											{
												flag4 = true;
											}
										}
										if (flag3 & flag4)
										{
											string left4 = xMLInfo;
											if (Operators.CompareString(left4, "0", TextCompare: false) >= 0 && Operators.CompareString(left4, "9", TextCompare: false) <= 0)
											{
												text7 += xMLInfo;
											}
											else if (Operators.CompareString(left4, ".", TextCompare: false) != 0)
											{
												break;
											}
										}
										if (Operators.CompareString(xMLInfo, "[", TextCompare: false) == 0)
										{
											flag3 = true;
										}
									}
									long num8 = (long)Math.Round(Conversion.Val(text6));
									long num9 = (long)Math.Round(Conversion.Val(text7));
									count = Strings.InStr(text4, "] of ");
									text4 = text4;
									string text8 = "";
									int num16 = count + 5;
									int num17 = Strings.Len(text4);
									for (int k = num16; k <= num17; k++)
									{
										xMLInfo = Strings.Mid(text4, k, 1);
										text8 += xMLInfo;
									}
									long num12 = num9 - num8;
									count = Information.UBound(arg_arrstrUDT999Name);
									arg_arrstrUDT999Name = (string[])Utils.CopyArray(arg_arrstrUDT999Name, new string[(int)(count + num12 + 1) + 1]);
									arg_arrstrUDT999DataTyp = (string[])Utils.CopyArray(arg_arrstrUDT999DataTyp, new string[(int)(count + num12 + 1) + 1]);
									arg_arrlngUDT999Byte = (long[])Utils.CopyArray(arg_arrlngUDT999Byte, new long[(int)(count + num12 + 1) + 1]);
									array = (int[])Utils.CopyArray(array, new int[(int)(count + num12 + 1) + 1]);
									array2 = (int[])Utils.CopyArray(array2, new int[(int)(count + num12 + 1) + 1]);
									array3 = (int[])Utils.CopyArray(array3, new int[(int)(count + num12 + 1) + 1]);
									array4 = (int[])Utils.CopyArray(array4, new int[(int)(count + num12 + 1) + 1]);
									count = Information.UBound(arg_arrstrUDT999Name);
									if (num8 > num9)
									{
										break;
									}
									num5--;
									int num18 = (int)num8;
									int num19 = (int)num9;
									for (int k = num18; k <= num19; k++)
									{
										num5++;
										switch (text8)
										{
										case "Bool":
											array2[(int)num5] = array4[(int)(num5 - 1)];
											array[(int)num5] = array3[(int)(num5 - 1)];
											array4[(int)num5] = array2[(int)num5] + 1;
											if (array4[(int)num5] >= 8)
											{
												array4[(int)num5] = 0;
												array3[(int)num5] = array[(int)num5] + 1;
											}
											else
											{
												array3[(int)num5] = array[(int)num5];
											}
											arg_arrstrUDT999Name[(int)num5] = xMLInfoNS + "[" + Conversions.ToString(k) + "]";
											arg_arrstrUDT999DataTyp[(int)num5] = text4;
											arg_arrlngUDT999Byte[(int)num5] = array[(int)num5];
											break;
										case "Byte":
										case "Char":
										case "SInt":
										case "USInt":
											array2[(int)num5] = 0;
											array[(int)num5] = array3[(int)(num5 - 1)];
											array4[(int)num5] = 0;
											array3[(int)num5] = array[(int)num5] + 1;
											arg_arrstrUDT999Name[(int)num5] = xMLInfoNS + "[" + Conversions.ToString(k) + "]";
											arg_arrstrUDT999DataTyp[(int)num5] = text4;
											arg_arrlngUDT999Byte[(int)num5] = array[(int)num5];
											break;
										case "Word":
										case "Int":
										case "UInt":
										case "S5Time":
											if (unchecked(array3[checked((int)(num5 - 1))] % 2) == 0)
											{
												array2[(int)num5] = 0;
												array[(int)num5] = array3[(int)(num5 - 1)];
												array4[(int)num5] = 0;
												array3[(int)num5] = array[(int)num5] + 2;
											}
											else
											{
												array2[(int)num5] = 0;
												array[(int)num5] = array3[(int)(num5 - 1)] + 1;
												array4[(int)num5] = 0;
												array3[(int)num5] = array[(int)num5] + 2;
											}
											arg_arrstrUDT999Name[(int)num5] = xMLInfoNS + "[" + Conversions.ToString(k) + "]";
											arg_arrstrUDT999DataTyp[(int)num5] = text4;
											arg_arrlngUDT999Byte[(int)num5] = array[(int)num5];
											break;
										default:
											if (unchecked(array3[checked((int)(num5 - 1))] % 2) == 0)
											{
												array2[(int)num5] = 0;
												array[(int)num5] = array3[(int)(num5 - 1)];
												array4[(int)num5] = 0;
												array3[(int)num5] = array[(int)num5] + 4;
											}
											else
											{
												array2[(int)num5] = 0;
												array[(int)num5] = array3[(int)(num5 - 1)] + 1;
												array4[(int)num5] = 0;
												array3[(int)num5] = array[(int)num5] + 4;
											}
											arg_arrstrUDT999Name[(int)num5] = xMLInfoNS + "[" + Conversions.ToString(k) + "]";
											arg_arrstrUDT999DataTyp[(int)num5] = text4;
											arg_arrlngUDT999Byte[(int)num5] = array[(int)num5];
											break;
										}
									}
									if (unchecked(array3[checked((int)num5)] % 2) == 0)
									{
										array4[(int)num5] = 0;
										break;
									}
									array4[(int)num5] = 0;
									array3[(int)num5] = array[(int)num5] + 1;
									break;
								}
								default:
									if (unchecked(array3[checked((int)(num5 - 1))] % 2) == 0)
									{
										array2[(int)num5] = 0;
										array[(int)num5] = array3[(int)(num5 - 1)];
										array4[(int)num5] = 0;
										array3[(int)num5] = array[(int)num5] + 4;
									}
									else
									{
										array2[(int)num5] = 0;
										array[(int)num5] = array3[(int)(num5 - 1)] + 1;
										array4[(int)num5] = 0;
										array3[(int)num5] = array[(int)num5] + 4;
									}
									arg_arrstrUDT999Name[(int)num5] = xMLInfoNS;
									arg_arrstrUDT999DataTyp[(int)num5] = text4;
									arg_arrlngUDT999Byte[(int)num5] = array[(int)num5];
									break;
								}
							}
							text2 = Strings.Replace(text2, "Bool;", "BOOL;");
							text2 = Strings.Replace(text2, "Byte;", "BYTE;");
							text2 = Strings.Replace(text2, "Word;", "WORD;");
							text2 = Strings.Replace(text2, "Int;", "INT;");
							text2 = Strings.Replace(text2, "String;", "STRING;");
							text2 = Strings.Replace(text2, "USInt;", "BYTE;");
							text2 = Strings.Replace(text2, "USINT;", "BYTE;");
							AwlZielDatei.WriteLine(text2);
							if (blnDetailausgabe)
							{
								GUI.AddListboxDetail(text2, Clear: false);
							}
							InfoZielDatei.WriteLine(text2);
						}
					}
					num = 21L;
					AwlZielDatei.WriteLine("END_STRUCT");
					AwlZielDatei.WriteLine("END_TYPE");
					num = 22L;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text9 = "Error: 261," + Conversions.ToString(num) + "," + Conversions.ToString(intFBNr) + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text9, Clear: false);
				}
				GUI.AddListBoxStatus(text9, Clear: false);
				InfoZielDatei.WriteLine(text9);
				result = Conversions.ToString(Value: false);
				ProjectData.ClearProjectError();
				goto IL_1a05;
			}
			result = Conversions.ToString(Value: true);
			goto IL_1a05;
		}
		IL_1a05:
		return result;
	}

	private string FB_AWL_Header(ref StreamWriter AwlZielDatei, ref StreamWriter InfoZielDatei, ref StreamWriter ErrorZielDatei, ref XmlDocument Ourxml, ref XmlNamespaceManager OurNSmgr, ref XmlNode nodeHeader, string strNS, ref XmlNode nodeMTxt, string strMTxt, ref string strFBNrTyp, ref string strUDT99xName, ref string[] arrstr_KeyWords, ref string[,] arrstrFB, ref string[,] arrstrFBInfo, ref string[,] arrstrFBInfoZ, ref long[,] arrlngFBInfo, ref long[,] arrlngFBInfoZ, ref string[,] arrstrSKInfo, ref string[,] arrstrSKInfoZ, ref long[,] arrlngSKInfo, ref long[,] arrlngSKInfoZ, ref string[,] arrstrSKVerweigung)
	{
		string text = Conversions.ToString(DateAndTime.Now);
		checked
		{
			string result;
			try
			{
				XmlNode xmlNode = Ourxml.DocumentElement.SelectNodes(".//SW.Blocks.FB")[0];
				XmlNode node = xmlNode.SelectSingleNode("ObjectList");
				string text2 = (strSKName = GetMultilingualNetworkTitle(ref OurNSmgr, ref node, "Title"));
				XmlNode node2 = xmlNode.SelectSingleNode("ObjectList");
				string multilingualNetworkTitle = GetMultilingualNetworkTitle(ref OurNSmgr, ref node2, "Comment");
				multilingualNetworkTitle = Strings.Replace(multilingualNetworkTitle, "\r\n", "\r\n//");
				multilingualNetworkTitle = "//" + multilingualNetworkTitle;
				string text3 = " ";
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text3, Clear: false);
				}
				InfoZielDatei.WriteLine(text3);
				string xMLInfo = GetXMLInfo(ref nodeHeader, "Number", "", -1);
				arrstrFBStaticAddressAbsolutDBNr = "DB" + xMLInfo;
				intFBNr = Conversions.ToLong(xMLInfo);
				intSKNr = (int)(intFBNr - 1000);
				if ((intSKNr > 255) | (intSKNr < 1))
				{
					intSKNr = 0;
				}
				strFBNrTyp = Conversions.ToString(intFBNr);
				xMLInfo = ((Operators.CompareString(arrstr_KeyWords[10], "CrossRefYes", TextCompare: false) != 0) ? Conversions.ToString(intFBNr) : Conversions.ToString(intFBNr + 1000));
				if (intFBNr == 1037)
				{
					intFBNr = intFBNr;
				}
				text3 = "FUNCTION_BLOCK FB " + xMLInfo;
				string strAWLZeile = "FUNCTION_BLOCK FB " + Conversions.ToString(intFBNr);
				AwlZielDatei.WriteLine(text3);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, strAWLZeile, ref arrstrSKVerweigung);
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text3, Clear: false);
				}
				InfoZielDatei.WriteLine(text3);
				text3 = "TITLE =" + text2;
				AwlZielDatei.WriteLine(text3);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
				text3 = multilingualNetworkTitle;
				AwlZielDatei.WriteLine(text3);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
				text3 = "{ S7_language := '9(1) Englisch (USA)  " + text + "' }";
				AwlZielDatei.WriteLine(text3);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
				if (Operators.CompareString(GetXMLInfo(ref nodeHeader, "HeaderAuthor", "", -1), "", TextCompare: false) != 0)
				{
					text3 = "AUTHOR : " + GetXMLInfo(ref nodeHeader, "HeaderAuthor", "", -1);
					AwlZielDatei.WriteLine(text3);
					WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
				}
				if (Operators.CompareString(GetXMLInfo(ref nodeHeader, "HeaderFamily", "", -1), "", TextCompare: false) != 0)
				{
					text3 = "FAMILY : " + GetXMLInfo(ref nodeHeader, "HeaderFamily", "", -1);
					AwlZielDatei.WriteLine(text3);
					WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
				}
				if (Operators.CompareString(GetXMLInfo(ref nodeHeader, "HeaderName", "", -1), "", TextCompare: false) != 0)
				{
					text3 = "NAME : " + GetXMLInfo(ref nodeHeader, "HeaderName", "", -1);
					AwlZielDatei.WriteLine(text3);
					WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
				}
				if (Operators.CompareString(GetXMLInfo(ref nodeHeader, "HeaderVersion", "", -1), "", TextCompare: false) != 0)
				{
					text3 = "VERSION : " + GetXMLInfo(ref nodeHeader, "HeaderVersion", "", -1);
					AwlZielDatei.WriteLine(text3);
					WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
				}
				text3 = " ";
				AwlZielDatei.WriteLine(text3);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
				AwlZielDatei.WriteLine(text3);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
				text3 = "VAR";
				AwlZielDatei.WriteLine("VAR");
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
				XmlNodeList xmlNodeList = nodeHeader.SelectNodes("Interface", OurNSmgr)[0].SelectNodes(strNS + ":Sections", OurNSmgr);
				_ = xmlNodeList.Count;
				XmlNode node3 = xmlNodeList[0];
				XmlNodeList xmlNodeList2 = node3.SelectNodes(strNS + ":Section", OurNSmgr);
				_ = xmlNodeList2.Count;
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				string text4 = "-";
				bool flag4 = false;
				bool flag5 = false;
				string text5 = "-";
				strUDT99xName = "-";
				int num = xmlNodeList2.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					XmlNode node4 = xmlNodeList2[i];
					if (Operators.CompareString(GetXMLInfoNS(ref OurNSmgr, ref node3, "", strNS + ":Section", "Name", i + 1), "Static", TextCompare: false) != 0)
					{
						continue;
					}
					int num2 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node4, "", "nsIF:Member", "", 0));
					arrstrFBStaticName = new string[num2 + 1 + 1];
					arrstrFBStaticDataType = new string[num2 + 1 + 1];
					arrstrFBStaticDataTypeAbsolut = new string[num2 + 1 + 1];
					arrstrFBStaticDataIntgerAttribut = new string[num2 + 1 + 1];
					arrstrFBStaticDataIntgerAttributName = new string[num2 + 1 + 1];
					arrstrFBStaticDataIntgerAttributSystemDefined = new string[num2 + 1 + 1];
					arrstrFBStaticDataIntgerAttributInformative = new string[num2 + 1 + 1];
					arrstrFBStaticAddressAbsolut = new string[num2 + 1 + 1];
					arrstrFBStaticAddressAbsolutByteNr = new string[num2 + 1 + 1];
					arrstrFBStaticAddressAbsolutBitNr = new string[num2 + 1 + 1];
					arrstrFBStaticDataComment = new string[num2 + 1 + 1];
					int num3 = num2;
					for (int j = 1; j <= num3; j++)
					{
						string xMLInfoNS = GetXMLInfoNS(ref OurNSmgr, ref node4, "", "nsIF:Member", "Name", j);
						arrstrFBStaticName[j] = xMLInfoNS;
						string text6 = GetXMLInfoNS(ref OurNSmgr, ref node4, "", "nsIF:Member", "Datatype", j);
						arrstrFBStaticDataType[j] = text6;
						Strings.Mid(text6, 1, 1);
						if (Operators.CompareString(Strings.Mid(text6, 1, 1), "\"", TextCompare: false) == 0)
						{
							text6 = Strings.Mid(text6, 2, Strings.Len(text6) - 2);
						}
						XmlNode node5 = node4.SelectNodes("nsIF:Member", OurNSmgr)[j - 1];
						Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node5, "", "nsIF:Sections", "", 0));
						GetXMLInfoNS(ref OurNSmgr, ref node5, "", "nsIF:AttributeList", "IntegerAttribute", -1);
						arrstrFBStaticDataIntgerAttribut[j] = GetXMLInfoNS(ref OurNSmgr, ref node5, "nsIF:AttributeList", "nsIF:IntegerAttribute", "", -1);
						arrstrFBStaticDataIntgerAttributName[j] = GetXMLInfoNS(ref OurNSmgr, ref node5, "nsIF:AttributeList", "nsIF:IntegerAttribute", "Name", 1);
						arrstrFBStaticDataIntgerAttributSystemDefined[j] = GetXMLInfoNS(ref OurNSmgr, ref node5, "nsIF:AttributeList", "nsIF:IntegerAttribute", "SystemDefined", 1);
						arrstrFBStaticDataIntgerAttributInformative[j] = GetXMLInfoNS(ref OurNSmgr, ref node5, "nsIF:AttributeList", "nsIF:IntegerAttribute", "Informative", 1);
						unchecked
						{
							if ((Operators.CompareString(arrstrFBStaticDataIntgerAttribut[j], "", TextCompare: false) != 0) & (Operators.CompareString(arrstrFBStaticDataIntgerAttributName[j], "Offset", TextCompare: false) == 0) & (Operators.CompareString(arrstrFBStaticDataIntgerAttributSystemDefined[j], "true", TextCompare: false) == 0) & (Operators.CompareString(arrstrFBStaticDataIntgerAttributInformative[j], "true", TextCompare: false) == 0))
							{
								arrstrFBStaticAddressAbsolutByteNr[j] = Conversions.ToString(Conversions.ToInteger(arrstrFBStaticDataIntgerAttribut[j]) / 8);
								arrstrFBStaticAddressAbsolutBitNr[j] = Conversions.ToString(Conversions.ToInteger(arrstrFBStaticDataIntgerAttribut[j]) % 8);
							}
							GetXMLInfoNS(ref OurNSmgr, ref node5, "", "nsIF:Comment", "MultiLanguageText", -1);
							arrstrFBStaticDataComment[j] = GetXMLInfoNS(ref OurNSmgr, ref node5, "", "nsIF:Comment", "MultiLanguageText", -1);
							arrstrFBStaticDataComment[j] = GetXMLInfoNS(ref OurNSmgr, ref node5, "", "nsIF:Comment", "MultiLanguageText", -1);
						}
						string text7 = ((Strings.Len(arrstrFBStaticAddressAbsolutByteNr[j]) >= 5) ? arrstrFBStaticAddressAbsolutByteNr[j] : (Strings.Left("                                                                                ", 5 - Strings.Len(arrstrFBStaticAddressAbsolutByteNr[j])) + arrstrFBStaticAddressAbsolutByteNr[j]));
						switch (text6)
						{
						case "Bool":
							arrstrFBStaticAddressAbsolut[j] = arrstrFBStaticAddressAbsolutDBNr + ".DBX" + text7 + "." + arrstrFBStaticAddressAbsolutBitNr[j];
							break;
						case "Byte":
						case "Char":
						case "SInt":
						case "USInt":
							arrstrFBStaticAddressAbsolut[j] = arrstrFBStaticAddressAbsolutDBNr + ".DBB" + text7;
							break;
						case "Word":
						case "Int":
						case "UInt":
						case "S5Time":
							arrstrFBStaticAddressAbsolut[j] = arrstrFBStaticAddressAbsolutDBNr + ".DBW" + text7;
							break;
						case "DWord":
						case "DInt":
						case "UDInt":
						case "Real":
						case "Time":
							arrstrFBStaticAddressAbsolut[j] = arrstrFBStaticAddressAbsolutDBNr + ".DBD" + text7;
							break;
						}
						string text8 = GetAdressAbsolut(text6);
						arrstrFBStaticDataTypeAbsolut[j] = text8;
						if (Operators.CompareString(text8, "", TextCompare: false) == 0)
						{
							text8 = text6;
							if (!flag)
							{
								strFBNrTyp += ";xx";
								arrstrSKInfo[intSKNr, 269] = "xx";
							}
						}
						if (Operators.CompareString(text8, "UDT   998", TextCompare: false) == 0)
						{
							text8 = "UDT 998";
							strFBNrTyp += ";MK";
							arrstrSKInfo[intSKNr, 269] = "MK";
							arrstrSKInfo[intSKNr, 280] = xMLInfoNS;
							flag = true;
							flag2 = true;
							if (j == 1)
							{
								flag3 = true;
							}
							strUDT99xName = xMLInfoNS;
							arrstr_KeyWords[12] = strUDT99xName;
							text4 = xMLInfoNS;
						}
						if (Operators.CompareString(text8, "UDT   999", TextCompare: false) == 0)
						{
							text8 = "UDT 999";
							strFBNrTyp += ";SK";
							arrstrSKInfo[intSKNr, 269] = "SK";
							arrstrSKInfo[intSKNr, 280] = xMLInfoNS;
							flag = true;
							flag4 = true;
							if (j == 1)
							{
								flag5 = true;
							}
							strUDT99xName = xMLInfoNS;
							arrstr_KeyWords[11] = strUDT99xName;
							text5 = xMLInfoNS;
						}
						text3 = "  " + xMLInfoNS + " : " + text8 + "; ";
						AwlZielDatei.WriteLine(text3);
						WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
						if (blnDetailausgabe)
						{
							GUI.AddListboxDetail(text3, Clear: false);
						}
						InfoZielDatei.WriteLine(text3);
					}
					if (!flag)
					{
						string value = "-----------------------------------------------------";
						ErrorZielDatei.WriteLine(value);
						value = "Checking Code FB" + Conversions.ToString(intFBNr) + " declaration static datatype for sequence- or message-Block missing (DiagGen #219)";
						ErrorZielDatei.WriteLine(value);
						continue;
					}
					if (flag2 & !flag3)
					{
						string value = "-----------------------------------------------------";
						ErrorZielDatei.WriteLine(value);
						value = "Checking Code FB" + Conversions.ToString(intFBNr) + " declaration static datatype " + text4 + " must be first (DiagGen #219)";
						ErrorZielDatei.WriteLine(value);
						Interaction.MsgBox(value);
					}
					if (flag4 & !flag5)
					{
						string value = "-----------------------------------------------------";
						ErrorZielDatei.WriteLine(value);
						value = "Checking Code FB" + Conversions.ToString(intFBNr) + " declaration static datatype " + text4 + " must be first (DiagGen #219)";
						ErrorZielDatei.WriteLine(value);
						Interaction.MsgBox(value);
					}
				}
				if (!flag2 & !flag4)
				{
					string value = "-----------------------------------------------------";
					ErrorZielDatei.WriteLine(value);
					value = "Checking Code FB" + Conversions.ToString(intFBNr) + " declaration static datatype " + text4 + "/" + text5 + " missing (DiagGen #219)";
					ErrorZielDatei.WriteLine(value);
					Interaction.MsgBox(value);
				}
				text3 = "END_VAR";
				AwlZielDatei.WriteLine(text3);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
				text3 = "BEGIN";
				AwlZielDatei.WriteLine(text3);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
				result = "0";
				arrlngSKInfo[intSKNr, 269] = -1L;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(ex2.Message, Clear: false);
				}
				result = ex2.Message;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private string AwlCode_STL(StreamWriter AwlZielDatei, ref StreamWriter InfoZielDatei, ref StreamWriter ErrorZielDatei, ref XmlDocument Ourxml, ref XmlNamespaceManager OurNSmgr, ref XmlNode nodeNW, string strNS, string[] arrstr_DBZugriffeFBAbsolut, string[] arrstr_DBZugriffeFBSymb, string[] arrstr_DBZugriffeFBSymbDBName, string[] arrstr_DBZugriffeFBSymbVariableName, ref int intZeigerDBZugriffeFB, ref string[] arrstr_QV, string strFBNrNWNr, ref string strMessageNo, ref string[,] arrstrStepNr_Comment, string strNWTitle, string strNWComment, ref string strNWLabel, ref string[] arrstr_KeyWords, ref string[,] arrstrFB, ref string[,] arrstrFBInfo, ref string[,] arrstrFBInfoZ, ref long[,] arrlngFBInfo, ref long[,] arrlngFBInfoZ, ref string[,] arrstrSKInfo, ref string[,] arrstrSKInfoZ, ref long[,] arrlngSKInfo, ref long[,] arrlngSKInfoZ, ref string[] arrstrOperand, ref long[,] arrlngOperandInfo, int FBNr, int NWNr, string Typ, ref string[,] arrstrSKVerweigung)
	{
		string text = null;
		string left = "xx";
		string text2 = "0000";
		string text3 = "0";
		checked
		{
			if (Strings.Len(strFBNrNWNr) >= 9)
			{
				left = Strings.Mid(strFBNrNWNr, 6, 2);
				text2 = Strings.Mid(strFBNrNWNr, 1, 4);
				text3 = Strings.Mid(strFBNrNWNr, 9, Strings.Len(strFBNrNWNr) - 8);
			}
			XmlNodeList xmlNodeList = nodeNW.SelectNodes(strNS + ":StlStatement", OurNSmgr);
			if (blnDetailausgabe)
			{
				GUI.AddListboxDetail("AwlStatement.Count = " + Conversions.ToString(xmlNodeList.Count), Clear: false);
			}
			InfoZielDatei.WriteLine("AwlStatement.Count = " + Conversions.ToString(xmlNodeList.Count));
			if (blnDetailausgabe)
			{
				GUI.AddListboxDetail("", Clear: false);
			}
			InfoZielDatei.WriteLine(" ");
			bool flag = false;
			int num = -1;
			strNWLabel = "";
			int num2 = xmlNodeList.Count - 1;
			int num3 = default;
			int num14 = default;
			for (int i = 0; i <= num2; i++)
			{
				_ = 10000 * (num3 + 1) + i;
				string text4 = Conversions.ToString(i + 1);
				XmlNode node = xmlNodeList[i];
				XmlNode node2 = node.SelectNodes(strNS + ":Access", OurNSmgr)[0];
				string xMLInfoNS = GetXMLInfoNS(ref OurNSmgr, ref node, strNS + ":LabelDeclaration", strNS + ":Label", "Name", 1);
				string xMLInfoNS2 = GetXMLInfoNS(ref OurNSmgr, ref node2, "", strNS + ":Label", "Name", 1);
				if ((Operators.CompareString(strNWLabel, "", TextCompare: false) == 0) & (Operators.CompareString(xMLInfoNS, "", TextCompare: false) != 0))
				{
					strNWLabel = xMLInfoNS;
				}
				string xMLInfoNS3 = GetXMLInfoNS(ref OurNSmgr, ref node, "", strNS + ":StlToken", "Text", 1);
				bool flag2;
				if ((Operators.CompareString(xMLInfoNS3, "", TextCompare: false) != 0) & (Operators.CompareString(Typ, "FB", TextCompare: false) == 0))
				{
					string text5 = "AWL: " + xMLInfoNS3;
					flag2 = false;
					long num4 = arrlngFBInfoZ[141, 0];
					for (long num5 = 1L; num5 <= num4; num5++)
					{
						if (Operators.CompareString(arrstrFBInfoZ[141, (int)num5], text5, TextCompare: false) == 0)
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						arrlngFBInfoZ[141, 0] = arrlngFBInfoZ[141, 0] + 1;
						arrstrFBInfoZ[141, (int)arrlngFBInfoZ[141, 0]] = text5;
						arrstrFBInfoZ[141, 0] = Conversions.ToString(arrlngFBInfoZ[141, 0]);
					}
				}
				string xMLInfoNS4 = GetXMLInfoNS(ref OurNSmgr, ref node, "", strNS + ":Access", "Type", 1);
				string xMLInfoNS5 = GetXMLInfoNS(ref OurNSmgr, ref node, "", strNS + ":Access", "Scope", 1);
				string xMLInfoNS6 = GetXMLInfoNS(ref OurNSmgr, ref node, strNS + ":Access", strNS + ":Address", "BitOffset", 1);
				string xMLInfoNS7 = GetXMLInfoNS(ref OurNSmgr, ref node, strNS + ":Access", strNS + ":Address", "BlockNumber", 1);
				string xMLInfoNS8 = GetXMLInfoNS(ref OurNSmgr, ref node, strNS + ":Access", strNS + ":Address", "Area", 1);
				GetXMLInfoNS(ref OurNSmgr, ref node, strNS + ":Access", strNS + ":ConstantType", "", 1);
				string text6 = GetXMLInfoNS(ref OurNSmgr, ref node, strNS + ":Access", strNS + ":ConstantValue", "", -1);
				if (Strings.InStr(text6, "Dec_signed") != 0)
				{
					int num6 = Strings.InStr(text6, "Dec_signed");
					text6 = Strings.Left(text6, num6 - 1);
				}
				int num7 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Symbol", strNS + ":Component", "", 0));
				string[] array = new string[num7 + 1];
				string text7 = "";
				string text8 = "";
				string text9 = "";
				string text10 = "";
				if (num7 > 0)
				{
					XmlNode xmlNode = node2.SelectNodes(strNS + ":Symbol", OurNSmgr)[0];
					int num8 = num7;
					for (int j = 1; j <= num8; j++)
					{
						XmlNode node3 = xmlNode.SelectNodes(strNS + ":Component", OurNSmgr)[j - 1];
						array[j] = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Symbol", strNS + ":Component", "Name", j);
						string xMLInfoNS9 = GetXMLInfoNS(ref OurNSmgr, ref node3, "", strNS + ":Access", "Scope", 1);
						string xMLInfoNS10 = GetXMLInfoNS(ref OurNSmgr, ref node3, "", strNS + ":Constant", "Name", 1);
						GetXMLInfoNS(ref OurNSmgr, ref node3, strNS + ":Constant", strNS + ":ConstantType", "", -1);
						string xMLInfoNS11 = GetXMLInfoNS(ref OurNSmgr, ref node3, strNS + ":Constant", strNS + ":ConstantValue", "", -1);
						string text11 = xMLInfoNS9 switch
						{
							"LiteralConstant" => "[" + xMLInfoNS11 + "]", 
							"GlobalConstant" => "[" + xMLInfoNS10 + "]", 
							"LocalConstant" => "[" + xMLInfoNS11 + "]", 
							_ => "", 
						};
						if (j > 1)
						{
							if (Operators.CompareString(xMLInfoNS5, "GlobalVariable", TextCompare: false) == 0)
							{
								text7 = ((j != 2) ? (text7 + "." + array[j] + text11) : ("\"" + text7 + "\"." + array[j] + text11));
								text8 = text8 + "." + array[j] + text11;
							}
							else
							{
								text7 = text7 + "." + array[j] + text11;
								text8 = text7;
							}
						}
						else
						{
							text7 = array[j] + text11;
							text8 = text7;
						}
						switch (j)
						{
						case 1:
							text9 = array[j] + text11;
							break;
						case 2:
							text10 = array[j] + text11;
							break;
						default:
							text10 = text10 + "." + array[j] + text11;
							break;
						}
					}
				}
				string text12 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Symbol", strNS + ":Address", "Informative", 1);
				string text13 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Symbol", strNS + ":Address", "BitOffset", 1);
				int num9 = 0;
				int num10 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node2, "", strNS + ":Component", "", 0));
				for (int k = 1; k <= num10; k++)
				{
					string xMLInfoNS12 = GetXMLInfoNS(ref OurNSmgr, ref node2, "", strNS + ":Component", "SliceAccessModifier", k);
					if (Operators.CompareString(xMLInfoNS12, "", TextCompare: false) == 0)
					{
						continue;
					}
					if (Operators.CompareString(Strings.Left(xMLInfoNS12, 1), "x", TextCompare: false) == 0)
					{
						num9 = Conversions.ToInteger(Strings.Right(xMLInfoNS12, Strings.Len(xMLInfoNS12) - 1));
						if (Operators.CompareString(text13, "", TextCompare: false) != 0)
						{
							Conversions.ToInteger(text13);
							text13 = Conversions.ToString(Conversions.ToInteger(text13) + num9);
						}
					}
					break;
				}
				string xMLInfoNS13 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Symbol", strNS + ":Address", "Type", 1);
				string xMLInfoNS14 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Symbol", strNS + ":Address", "Area", 1);
				string xMLInfoNS15 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Symbol", strNS + ":Address", "BlockNumber", 1);
				string text14 = GetAdressAbsolut(text8);
				string text15 = ((Operators.CompareString(text14, "", TextCompare: false) == 0) ? text7 : text14);
				if (Operators.CompareString(xMLInfoNS14, "None", TextCompare: false) == 0)
				{
					arrlngFBInfoZ[137, 0] = arrlngFBInfoZ[137, 0] + 1;
					arrstrFBInfoZ[137, (int)arrlngFBInfoZ[137, 0]] = strFBNrNWNr;
					arrlngFBInfoZ[137, 0] = arrlngFBInfoZ[137, 0] + 1;
					arrstrFBInfoZ[137, (int)arrlngFBInfoZ[137, 0]] = text15;
					arrstrFBInfoZ[137, 0] = Conversions.ToString(arrlngFBInfoZ[137, 0]);
				}
				if (Operators.CompareString(text12, null, TextCompare: false) == 0)
				{
					text12 = Conversions.ToString(Value: false);
				}
				string strAdresse;
				if (Conversions.ToBoolean(text12))
				{
					string text17;
					string text16;
					unchecked
					{
						text16 = Conversions.ToString(Conversions.ToInteger(xMLInfoNS6) / 8);
						text17 = Conversions.ToString(Conversions.ToInteger(text13) % 8);
					}
					switch (xMLInfoNS13)
					{
					case "Bool":
						switch (xMLInfoNS14)
						{
						case "Memory":
							strAdresse = "%M" + text16 + "." + text17;
							text15 = MakeAddress(strAdresse, 0);
							break;
						case "Input":
							strAdresse = "%E" + text16 + "." + text17;
							text15 = MakeAddress(strAdresse, 0);
							break;
						case "Output":
							strAdresse = "%A" + text16 + "." + text17;
							text15 = MakeAddress(strAdresse, 0);
							break;
						case "Timer":
							strAdresse = "%T" + text13;
							text15 = MakeAddress(strAdresse, 0);
							break;
						case "Counter":
							strAdresse = "%C" + text13;
							text15 = MakeAddress(strAdresse, 0);
							break;
						case "DB":
							text16 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text16)) + text16;
							text15 = "DB" + xMLInfoNS15 + ".DBX" + text16 + "." + text17;
							arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = text15;
							arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = text7;
							arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = text9;
							arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = text10;
							intZeigerDBZugriffeFB++;
							if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
							{
								arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
							}
							break;
						}
						break;
					case "Timer":
						if (Operators.CompareString(xMLInfoNS14, "Timer", TextCompare: false) == 0)
						{
							strAdresse = "%T" + text13;
							text15 = MakeAddress(strAdresse, 0);
						}
						break;
					case "Counter":
						if (Operators.CompareString(xMLInfoNS14, "Counter", TextCompare: false) == 0)
						{
							strAdresse = "%Z" + text13;
							text15 = MakeAddress(strAdresse, 0);
						}
						break;
					case "Byte":
					case "Char":
					case "SInt":
					case "USInt":
						switch (xMLInfoNS14)
						{
						case "Memory":
							strAdresse = "%MB" + text16;
							text15 = MakeAddress(strAdresse, 0);
							break;
						case "Input":
							strAdresse = "%EB" + text16;
							text15 = MakeAddress(strAdresse, 0);
							break;
						case "Output":
							strAdresse = "%AB" + text16;
							text15 = MakeAddress(strAdresse, 0);
							break;
						case "DB":
							text16 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text16)) + text16;
							text15 = "DB" + xMLInfoNS15 + ".DBB" + text16;
							arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = text15;
							arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = text7;
							arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = text9;
							arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = text10;
							intZeigerDBZugriffeFB++;
							if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
							{
								arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
							}
							break;
						}
						break;
					case "Word":
					case "Int":
					case "UInt":
					case "S5Time":
						switch (xMLInfoNS14)
						{
						case "Memory":
							strAdresse = "%MW" + text16;
							text15 = MakeAddress(strAdresse, 0);
							break;
						case "Input":
							strAdresse = "%EW" + text16;
							text15 = MakeAddress(strAdresse, 0);
							break;
						case "Output":
							strAdresse = "%AW" + text16;
							text15 = MakeAddress(strAdresse, 0);
							break;
						case "DB":
							text16 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text16)) + text16;
							text15 = "DB" + xMLInfoNS15 + ".DBW" + text16;
							arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = text15;
							arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = text7;
							arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = text9;
							arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = text10;
							intZeigerDBZugriffeFB++;
							if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
							{
								arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
							}
							break;
						}
						break;
					case "DWord":
					case "DInt":
					case "UDInt":
					case "Real":
					case "Time":
						switch (xMLInfoNS14)
						{
						case "Memory":
							strAdresse = "%MD" + text16;
							text15 = MakeAddress(strAdresse, 0);
							break;
						case "Input":
							strAdresse = "%ED" + text16;
							text15 = MakeAddress(strAdresse, 0);
							break;
						case "Output":
							strAdresse = "%AD" + text16;
							text15 = MakeAddress(strAdresse, 0);
							break;
						case "DB":
							text16 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text16)) + text16;
							text15 = "DB" + xMLInfoNS15 + ".DBD" + text16;
							arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = text15;
							arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = text7;
							arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = text9;
							arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = text10;
							intZeigerDBZugriffeFB++;
							if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
							{
								arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
							}
							break;
						}
						break;
					}
				}
				strAdresse = text15;
				string xMLInfoNS16 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":LineComment", strNS + ":Text", "", -1);
				string text18 = ((Operators.CompareString(xMLInfoNS16, null, TextCompare: false) != 0) ? ("  //" + xMLInfoNS16) : "");
				string text19;
				if (Operators.CompareString(xMLInfoNS, null, TextCompare: false) == 0)
				{
					text19 = "      ";
				}
				else
				{
					text19 = xMLInfoNS + ": ";
					if (Strings.Len(text19) < 6)
					{
						text19 += Strings.Mid("                                                                                ", 1, 6 - Strings.Len(text19));
					}
					num3 = 0;
					do
					{
						if (Operators.CompareString(arrstrStepNr_Comment[num3, 1], xMLInfoNS, TextCompare: false) == 0)
						{
							arrstrStepNr_Comment[num3, 2] = strNWTitle;
							arrstrStepNr_Comment[num3, 3] = strNWComment;
							break;
						}
						num3++;
					}
					while (num3 <= 255);
				}
				string strBefehl;
				string text20;
				switch (xMLInfoNS3)
				{
				case "Assign":
					strBefehl = "=";
					text20 = "; ";
					break;
				case "A_BRACK":
					strBefehl = ((!GUI.bMneInt) ? "U(" : "A(");
					text20 = "; ";
					break;
				case "AN_BRACK":
					strBefehl = ((!GUI.bMneInt) ? "UN(" : "AN(");
					text20 = "; ";
					break;
				case "O_BRACK":
					strBefehl = "O(";
					text20 = "; ";
					break;
				case "ON_BRACK":
					strBefehl = "ON(";
					text20 = "; ";
					break;
				case "BRACKET":
					strBefehl = ")";
					text20 = "; ";
					break;
				case "NOP_0":
					strBefehl = "NOP   0";
					text20 = "; ";
					break;
				case "NEG":
					strBefehl = "NOT";
					text20 = "; ";
					break;
				case "EMPTY_LINE":
					strBefehl = " ";
					text20 = "";
					break;
				case "COMMENT":
					strBefehl = " ";
					text20 = "";
					break;
				default:
					strBefehl = xMLInfoNS3;
					text20 = "; ";
					break;
				}
				strBefehl = MnemonikBefehl(strBefehl, GUI.bMneInt);
				num7 = Strings.Len(strBefehl);
				for (int j = num7; j <= 5; j++)
				{
					strBefehl += " ";
				}
				flag2 = false;
				string left2 = "";
				string text21;
				string text22;
				switch (xMLInfoNS5)
				{
				case "Label":
					text20 = "; ";
					text21 = text19 + strBefehl + xMLInfoNS2 + text20 + text18;
					text22 = " Zeile " + text4 + " " + text21;
					break;
				case "LocalVariable":
				{
					string text23;
					if (Operators.CompareString(text7, "__PlcmigTempFillBits_0B0", TextCompare: false) == 0)
					{
						text23 = "L      0.0";
					}
					else
					{
						text23 = "#" + text7;
						int num11 = Information.UBound(arrstrFBStaticName);
						for (int l = 1; l <= num11; l++)
						{
							if (Operators.CompareString(arrstrFBStaticName[l], text7, TextCompare: false) == 0)
							{
								string text24 = ((Strings.Len(arrstrFBStaticAddressAbsolutByteNr[l]) >= 5) ? arrstrFBStaticAddressAbsolutByteNr[l] : (Strings.Left("                                                                                ", 5 - Strings.Len(arrstrFBStaticAddressAbsolutByteNr[l])) + arrstrFBStaticAddressAbsolutByteNr[l]));
								_ = arrstrFBStaticAddressAbsolutBitNr[l];
								switch (arrstrFBStaticDataType[l])
								{
								case "Bool":
									text14 = arrstrFBStaticAddressAbsolutDBNr + ".DBX" + text24 + "." + arrstrFBStaticAddressAbsolutBitNr[l];
									flag2 = true;
									break;
								case "Byte":
								case "Char":
								case "SInt":
								case "USInt":
									text14 = arrstrFBStaticAddressAbsolutDBNr + ".DBB" + text24;
									flag2 = true;
									break;
								case "Word":
								case "Int":
								case "UInt":
								case "S5Time":
									text14 = arrstrFBStaticAddressAbsolutDBNr + ".DBW" + text24;
									flag2 = true;
									break;
								case "DWord":
								case "DInt":
								case "UDInt":
								case "Real":
								case "Time":
									text14 = arrstrFBStaticAddressAbsolutDBNr + ".DBD" + text24;
									flag2 = true;
									break;
								}
								break;
							}
						}
						if (flag2)
						{
							arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = text14;
							arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + text7;
							arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
							arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = text7;
							intZeigerDBZugriffeFB++;
							if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
							{
								arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
							}
							text23 = text14;
						}
					}
					text20 = "; ";
					text21 = text19 + xMLInfoNS2 + strBefehl + text23 + text20 + text18;
					text22 = " Zeile " + text4 + " " + text21;
					left2 = text14;
					break;
				}
				case null:
				case "":
					text21 = text19 + xMLInfoNS2 + strBefehl + text7 + text20 + text18;
					text22 = " Zeile " + text4 + " " + text21;
					break;
				case "GlobalVariable":
					text20 = "; ";
					text21 = text19 + xMLInfoNS2 + strBefehl + text15 + text20 + text18;
					text22 = ((Operators.CompareString(text14, "", TextCompare: false) == 0) ? (" Zeile " + text4 + " " + text19 + xMLInfoNS2 + " " + strBefehl + "  \"" + text15 + "\"" + text20 + "  \"" + text7 + "  " + text18) : (" Zeile " + text4 + " " + text19 + xMLInfoNS2 + " " + strBefehl + "  " + text15 + text20 + "  \"" + text7 + "  " + text18));
					left2 = text15;
					break;
				case "GlobalConstant":
					text20 = "; ";
					text21 = text19 + strBefehl + text6 + text20 + text18;
					text22 = " Zeile " + text4 + " " + text21;
					break;
				case "LiteralConstant":
					text20 = "; ";
					text21 = text19 + strBefehl + text6 + text20 + text18;
					text22 = " Zeile " + text4 + " " + text21;
					break;
				case "TypedConstant":
					text20 = "; ";
					text21 = text19 + strBefehl + text6 + text20 + text18;
					text22 = " Zeile " + text4 + " " + text21;
					break;
				case "Unnamed":
				{
					text20 = "; ";
					string text16 = Conversions.ToString(unchecked(Conversions.ToInteger(xMLInfoNS6) / 8));
					num7 = Strings.Len(text16);
					for (int j = num7; j <= 4; j++)
					{
						text16 = " " + text16;
					}
					string text17 = Conversions.ToString(unchecked(Conversions.ToInteger(xMLInfoNS6) % 8));
					switch (xMLInfoNS4)
					{
					case "Bool":
						text = xMLInfoNS8 + xMLInfoNS7 + ".DBX" + text16 + "." + text17;
						break;
					case "Byte":
					case "Char":
					case "SInt":
					case "USInt":
						text = xMLInfoNS8 + xMLInfoNS7 + ".DBB" + text16;
						break;
					case "Word":
					case "Int":
					case "UInt":
					case "S5Time":
						text = xMLInfoNS8 + xMLInfoNS7 + ".DBW" + text16;
						break;
					case "DWord":
					case "DInt":
					case "UDInt":
					case "Real":
					case "Time":
						text = xMLInfoNS8 + xMLInfoNS7 + ".DBD" + text16;
						break;
					}
					text21 = text19 + strBefehl + text + text20 + text18;
					text22 = " Zeile " + text4 + " " + text21;
					left2 = text;
					break;
				}
				default:
					text21 = text19 + xMLInfoNS5 + " ; " + xMLInfoNS4 + " ; " + strBefehl + " ;  " + xMLInfoNS2 + " ; " + xMLInfoNS6 + " ; " + xMLInfoNS8 + " ; " + text7 + " ; " + xMLInfoNS16;
					text22 = " Zeile " + text4 + " " + text21;
					break;
				}
				if (((Operators.CompareString(xMLInfoNS3, "Assign", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "S", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "R", TextCompare: false) == 0)) & (Operators.CompareString(xMLInfoNS5, "GlobalVariable", TextCompare: false) == 0))
				{
					int num12 = (int)Math.Round(Conversion.Val(arrstr_QV[0]));
					num12++;
					arrstr_QV[0] = Conversions.ToString(num12);
					if (num12 > Information.UBound(arrstr_QV))
					{
						arrstr_QV = (string[])Utils.CopyArray(arrstr_QV, new string[num12 + 10000 + 1]);
					}
					arrstr_QV[num12] = text15 + ";" + strFBNrNWNr + ";0";
				}
				if ((Operators.CompareString(xMLInfoNS3, "T", TextCompare: false) == 0) & !blnSWCheck_PulseOMSync & (Strings.InStr(text21, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[19]) > 0))
				{
					blnSWCheck_PulseOMSync = false;
					if ((Operators.CompareString(left, "SK", TextCompare: false) == 0) & !blnLastNetwork)
					{
						string value = "-----------------------------------------------------";
						ErrorZielDatei.WriteLine(value);
						value = "FB" + text2 + " network " + text3 + ": note branching #Sequence.stepNplus1 programing #sequence.pos_Pulse_OM_Sync missing (needed for synchronizing)";
						ErrorZielDatei.WriteLine(value);
					}
				}
				if ((Operators.CompareString(xMLInfoNS3, "Assign", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "S", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "R", TextCompare: false) == 0))
				{
					blnSWCheck_PulseOMSync = false;
				}
				if ((Operators.CompareString(xMLInfoNS3, "T", TextCompare: false) == 0) & (Strings.InStr(text21, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[19]) > 0))
				{
					blnSWCheck_PulseOMSync = false;
				}
				if ((Strings.InStr(text21, "AN    #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[20] + ";") > 0) | (Strings.InStr(text21, "UN    #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[20] + ";") > 0))
				{
					blnSWCheck_PulseOMSync = true;
				}
				strAdresse = text21;
				if (Strings.Len(text21) > 14)
				{
					if ((Operators.CompareString(Strings.Left(text21, 6), "      ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(text21, 13, 2), "DB", TextCompare: false) == 0))
					{
						strAdresse = ((!GUI.bMneInt) ? (Strings.Left(text21, 6) + "U     M      3.1; ") : (Strings.Left(text21, 6) + "A     M      3.1; "));
						string text25 = "      " + Strings.Right(text21, Strings.Len(text21) - 6);
						if (Operators.CompareString(Strings.Mid(text25, 7, 1), "O", TextCompare: false) == 0)
						{
							text25 = Strings.Left(text25, 6) + "A" + Strings.Right(text25, Strings.Len(text25) - 7);
						}
						AwlZielDatei.WriteLine(strAdresse);
						WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text21, ref arrstrSKVerweigung);
						if (Strings.InStr(text25, "DBX") > 0)
						{
							int num13 = Strings.InStr(text25, "DBX");
							string text26 = Strings.Left(text25, num13 + 2);
							string text27 = Strings.Right(text25, Strings.Len(text25) - num13 - 2);
							if (Operators.CompareString(Strings.Left(text27, 1), " ", TextCompare: false) != 0)
							{
								text25 = text26 + " " + text27;
							}
						}
						AwlZielDatei.WriteLine(text25);
						WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text21, ref arrstrSKVerweigung);
					}
					else
					{
						if (Strings.InStr(text21, "DBX") > 0)
						{
							int num13 = Strings.InStr(text21, "DBX");
							string text26 = Strings.Left(text21, num13 + 2);
							string text27 = Strings.Right(text21, Strings.Len(text21) - num13 - 2);
							if (Operators.CompareString(Strings.Left(text27, 1), " ", TextCompare: false) != 0)
							{
								text21 = text26 + " " + text27;
							}
						}
						if ((Strings.InStr(text21, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[7] + ";") > 0) & (Operators.CompareString(strBefehl, "=     ", TextCompare: false) != 0))
						{
							text21 = Strings.Replace(text21, arrstr_KeyWords[7], "c" + arrstr_KeyWords[7]);
						}
						AwlZielDatei.WriteLine(text21);
						WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text21, ref arrstrSKVerweigung);
					}
				}
				else
				{
					if (Strings.InStr(text21, "DBX") > 0)
					{
						int num13 = Strings.InStr(text21, "DBX");
						string text26 = Strings.Left(text21, num13 + 2);
						string text27 = Strings.Right(text21, Strings.Len(text21) - num13 - 2);
						if (Operators.CompareString(Strings.Left(text27, 1), " ", TextCompare: false) != 0)
						{
							text21 = text26 + " " + text27;
						}
					}
					AwlZielDatei.WriteLine(text21);
					WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text21, ref arrstrSKVerweigung);
				}
				if (Strings.InStr(text21, "=     #message.no_") > 0)
				{
					string text25 = "";
					for (int j = Strings.Len(text21) - 1; j >= 1; j += -1)
					{
						strAdresse = Strings.Mid(text21, j, 1);
						string left3 = strAdresse;
						if (Operators.CompareString(left3, "0", TextCompare: false) >= 0 && Operators.CompareString(left3, "9", TextCompare: false) <= 0)
						{
							text25 = strAdresse + text25;
						}
						else if (Operators.CompareString(left3, ";", TextCompare: false) != 0)
						{
							break;
						}
					}
					if (Operators.CompareString(strMessageNo, "", TextCompare: false) == 0)
					{
						strMessageNo = text25;
					}
					else
					{
						strMessageNo = strMessageNo + ";" + text25;
					}
				}
				if (flag && ((Strings.InStr(text21, "JU") > 0) | (Strings.InStr(text21, "SPA") > 0)))
				{
					arrstrStepNr_Comment[num14, 1] = xMLInfoNS2;
					num14++;
				}
				if (Strings.InStr(text21, "L     #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[3]) > 0)
				{
					num = i;
				}
				if (((Strings.InStr(text21, "JL") > 0) | (Strings.InStr(text21, "SPL") > 0)) && ((i >= 1) & (num == i - 1)))
				{
					flag = true;
					num14 = 0;
				}
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text22, Clear: false);
				}
				InfoZielDatei.WriteLine(text22);
				Operators.CompareString(left2, "", TextCompare: false);
			}
			return Conversions.ToString(Value: true);
		}
	}

	private string Redim_ArraysKOP(object intArrSize, object intArrSize2)
	{
		checked
		{
			arrLabels_strLabelName = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccessType = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccessScope = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccessSymbolName = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccessSymbolNameAbsolut = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccessSearchSymbolName = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccessSymbolName_Anfang = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccessSymbolName_Rest = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccessSymbolName_Teil1 = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccessSymbolName_Teil2 = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccessSymbolName_Teil3 = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccessLabelName = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccess_Symbol_Address_Informative = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccess_Symbol_Address_BitOffset = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccess_Symbol_Address_Type = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccess_Symbol_Address_Area = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccess_Symbol_Address_BlockNumber = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccessSymbolNameKennung = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccessConstantFormat = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strAccessConstant = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strCall_CallInfo_Name = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strCall_CallInfo_BlockType = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strCall_CallInfo_IntegerAttribute_Name = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strCall_CallInfo_IntegerAttribute_Informative = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strCall_CallInfo_IntegerAttribute_Blocknumber = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strCall_Parameter_Name = new string[Conversions.ToInteger(intArrSize) + 1, Conversions.ToInteger(intArrSize2) + 1];
			arrParts_strCall_Parameter_Type = new string[Conversions.ToInteger(intArrSize) + 1, Conversions.ToInteger(intArrSize2) + 1];
			arrParts_strCall_Parameter_Section = new string[Conversions.ToInteger(intArrSize) + 1, Conversions.ToInteger(intArrSize2) + 1];
			arrParts_strPartGate = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strPartGateOriginal = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strPartGateKonnektor = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_intPartGateOutInUID = new int[Conversions.ToInteger(intArrSize) + 1];
			arrParts_intPartGateOutInLfdNr = new int[Conversions.ToInteger(intArrSize) + 1];
			arrParts_intCounterOder = new int[Conversions.ToInteger(intArrSize) + 1];
			arrParts_intOderIndex1Klammerebene = new long[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strPartNegated_PinName = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strPartTemplateValueName = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strPartTemplateValueType = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_strPartTemplateValueTypeValue = new string[Conversions.ToInteger(intArrSize) + 1];
			arrParts_intPartTemplateValueIntValue = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_strPartConPinName = new string[Conversions.ToInteger(intArrSize) + 1];
			arrWires_strPartConPinName_InNr = new string[Conversions.ToInteger(intArrSize) + 1];
			arrWires_intPartConUID_In = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_intPartConUID_Powerrail_Count = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_intPartConUID_Powerrail_ListIn = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_intPartConUID_Operand = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_intPartConUID_In_IdentCon = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_intPartConUID_In1_IdentCon = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_intPartConUID_In2_IdentCon = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_intPartConUID_Out1_IdentCon = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_intPartConUID_Dest_IdentCon = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_intPartConUID_K_IdentCon = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_intPartConUID_Vorgaenger = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_intPartConUID_Out_CountIn = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_intPartConOut_ListeIn = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_intPartConOut_ListeAWL = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWireOut = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWireOutInUId = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWireOutInLfdNr = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWirePowerRail = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWireOutStartIndex = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWireOutEndeOderUID = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWireOutABrackOderUID = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWireOutEndeOderUIDLfdNr = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWireOutEndeCoilUID = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWireOutLADAUX = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWireOutInfo = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWires_strNameCon_Name = new string[Conversions.ToInteger(intArrSize) + 1, Conversions.ToInteger(intArrSize2) + 1];
			arrWires_strIdentCon_UID = new string[Conversions.ToInteger(intArrSize) + 1, Conversions.ToInteger(intArrSize2) + 1];
			arrWireAWL = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWireAWLIndexABRACK = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWireAWLKorr = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWireAWLKLammerEbene = new long[Conversions.ToInteger(intArrSize) + 1];
			arrWireAWLPowerRailNo = new long[Conversions.ToInteger(intArrSize) + 1];
			return Conversions.ToString(Value: true);
		}
	}

	private string ReadXML_Network_LAD_CLASSIC(ref StreamWriter InfoZielDatei, ref StreamWriter ErrorZielDatei, ref XmlDocument Ourxml, ref XmlNamespaceManager OurNSmgr, ref XmlNode nodeNW, string strNS, ref string[,] arrstrFBInfo, ref string[,] arrstrFBInfoZ, ref long[,] arrlngFBInfo, ref long[,] arrlngFBInfoZ, string strFBNrNWNr, ref string[] arrstrOperand, ref long[,] arrlngOperandInfo, int FBNr, int NWNr, string Typ)
	{
		string text = null;
		string text2 = null;
		string text3 = null;
		string result = default;
		checked
		{
			try
			{
				text3 = Conversions.ToString(0);
				intArraySize = 10000L;
				intArraySize2 = 10L;
				Redim_ArraysKOP(intArraySize, intArraySize2);
				intPartConOut_ListeIn_letzterEintrag = 0L;
				intPartConOut_ListeIn_LesezeigerAWL = 0L;
				intPartConOut_ListeAWL_letzterEintrag = 0L;
				intPartConOut_ListeAWL_LesezeigerAWL = 0L;
				int num = 0;
				intZaehlerCoilMove = 0L;
				arrKlammerEbenePartconUId = new long[101];
				arrKlammerEbeneAnzOderZweige = new long[101];
				arrAnzAnweisImOderZweige = new long[101];
				arrWireOut[0] = 0L;
				intletzterIndex_ArrWireOut = 0L;
				intletzterIndex_ArrWirePowerRail = 0L;
				blnZuweisUswVorhanden = false;
				blnUnzAnwVorhanden = false;
				arrWireAWL[0] = 0L;
				arrWireAWLIndexABRACK[0] = 0L;
				arrWireAWLKorr[0] = 0L;
				arrWireAWLKLammerEbene[0] = 0L;
				arrWireAWLPowerRailNo[0] = 0L;
				blnAbbruchNWzuGross = false;
				text3 = Conversions.ToString(1);
				text3 = Conversions.ToString(12);
				XmlNodeList xmlNodeList = nodeNW.SelectNodes(strNS + ":Parts", OurNSmgr);
				text3 = Conversions.ToString(13);
				int num2 = xmlNodeList.Count - 1;
				int num3 = 0;
				long num4 = default;
				string text4;
				if (num3 <= num2)
				{
					XmlNode node = xmlNodeList[num3];
					num4 = Conversions.ToLong(GetXMLInfoNS(ref OurNSmgr, ref node, "", strNS + ":Part", "", 0));
					text4 = " ";
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
					text4 = "FB" + Conversions.ToString(FBNr) + " Network " + Conversions.ToString(NWNr) + ": Control Parts.Count = " + Conversions.ToString(num4);
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
				}
				XmlNodeList xmlNodeList2 = nodeNW.SelectNodes(strNS + ":Wires", OurNSmgr);
				int num5 = xmlNodeList2.Count - 1;
				num3 = 0;
				long num6 = default;
				if (num3 <= num5)
				{
					XmlNode node2 = xmlNodeList2[num3];
					num6 = Conversions.ToLong(GetXMLInfoNS(ref OurNSmgr, ref node2, "", strNS + ":Wire", "", 0));
					text4 = " ";
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
					text4 = "FB" + Conversions.ToString(FBNr) + " Network " + Conversions.ToString(NWNr) + ": Control Wires.Count = " + Conversions.ToString(num6);
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
				}
				if ((num4 > arrlngOperandInfo[0, 2]) | (num6 > arrlngOperandInfo[0, 3]))
				{
					blnAbbruchNWzuGross = true;
					if (Operators.CompareString(Typ, "FB", TextCompare: false) == 0)
					{
						string value = "-----------------------------------------------------";
						ErrorZielDatei.WriteLine(value);
						if (num4 > arrlngOperandInfo[0, 2])
						{
							value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " abort; not readable for operator on HMI diagnosis; too many operands;  & Parts.Count = " + Conversions.ToString(num4) + " (DiagGen #211)";
							ErrorZielDatei.WriteLine(value);
						}
						if (num6 > arrlngOperandInfo[0, 3])
						{
							value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " abort; not readable for operator on HMI diagnosis; too many contacts;  & Wires.Count = " + Conversions.ToString(num6) + " (DiagGen #211)";
							ErrorZielDatei.WriteLine(value);
						}
					}
					goto IL_4574;
				}
				XmlNodeList xmlNodeList3 = nodeNW.SelectNodes(strNS + ":Labels", OurNSmgr);
				text4 = " ";
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text4, Clear: false);
				}
				InfoZielDatei.WriteLine(text4);
				text4 = "Labels.Count = " + Conversions.ToString(xmlNodeList3.Count);
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text4, Clear: false);
				}
				InfoZielDatei.WriteLine(text4);
				int num7 = xmlNodeList3.Count - 1;
				for (num3 = 0; num3 <= num7; num3++)
				{
					XmlNode node3 = xmlNodeList3[num3];
					int num8 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node3, "", strNS + ":LabelDeclaration", "", 0));
					text4 = "LabelDeclaration.Count = " + Conversions.ToString(num8);
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
					int num9 = num8;
					for (int i = 1; i <= num9; i++)
					{
						string xMLInfoNS = GetXMLInfoNS(ref OurNSmgr, ref node3, "", strNS + ":LabelDeclaration", "UId", i);
						string xMLInfoNS2 = GetXMLInfoNS(ref OurNSmgr, ref node3, "", strNS + ":Label", "Name", i);
						arrLabels_strLabelName[Conversions.ToInteger(xMLInfoNS)] = xMLInfoNS2;
						arrLabels_strLabelName[0] = xMLInfoNS2;
						text4 = "LabelDeclaration(" + Conversions.ToString(i) + ")  UId = " + xMLInfoNS + "  Label Name = " + xMLInfoNS2;
						if (blnDetailausgabe)
						{
							GUI.AddListboxDetail(text4, Clear: false);
						}
						InfoZielDatei.WriteLine(text4);
					}
				}
				text3 = Conversions.ToString(2);
				XmlNodeList xmlNodeList4 = nodeNW.SelectNodes(strNS + ":Parts", OurNSmgr);
				text4 = " ";
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text4, Clear: false);
				}
				InfoZielDatei.WriteLine(text4);
				text4 = "Parts.Count = " + Conversions.ToString(xmlNodeList4.Count);
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text4, Clear: false);
				}
				InfoZielDatei.WriteLine(text4);
				text3 = Conversions.ToString(21);
				intPartsHoechsteUID = 0;
				int num10 = xmlNodeList4.Count - 1;
				int num21;
				for (num3 = 0; num3 <= num10; num3++)
				{
					XmlNode node4 = xmlNodeList4[num3];
					int num8 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node4, "", strNS + ":Part", "", 0));
					text4 = "Part.Count = " + Conversions.ToString(num8);
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
					XmlNodeList xmlNodeList5 = node4.SelectNodes(strNS + ":Part", OurNSmgr);
					int num11 = num8;
					for (int i = 1; i <= num11; i++)
					{
						string xMLInfoNS = GetXMLInfoNS(ref OurNSmgr, ref node4, "", strNS + ":Part", "UId", i);
						string xMLInfoNS3 = GetXMLInfoNS(ref OurNSmgr, ref node4, "", strNS + ":Part", "Name", i);
						if ((Operators.CompareString(xMLInfoNS3, "", TextCompare: false) != 0) & (Operators.CompareString(Typ, "FB", TextCompare: false) == 0))
						{
							string text5 = "KOP: " + xMLInfoNS3;
							bool flag = false;
							int num12 = (int)arrlngFBInfoZ[141, 0];
							for (int j = 1; j <= num12; j++)
							{
								if (Operators.CompareString(arrstrFBInfoZ[141, j], text5, TextCompare: false) == 0)
								{
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								arrlngFBInfoZ[141, 0] = arrlngFBInfoZ[141, 0] + 1;
								arrstrFBInfoZ[141, (int)arrlngFBInfoZ[141, 0]] = text5;
								arrstrFBInfoZ[141, 0] = Conversions.ToString(arrlngFBInfoZ[141, 0]);
							}
						}
						GetXMLInfoNS(ref OurNSmgr, ref node4, strNS + ":Part", strNS + ":TemplateValue", "Name", i);
						GetXMLInfoNS(ref OurNSmgr, ref node4, strNS + ":Part", strNS + ":TemplateValue", "Type", i);
						if ((Operators.CompareString(xMLInfoNS3, "Coil", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "SCoil", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "RCoil", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "PBox", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "NBox", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "Move", TextCompare: false) == 0))
						{
							intZaehlerCoilMove++;
						}
						if ((Operators.CompareString(xMLInfoNS3, "Coil", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "Move", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "JMove", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "Jump", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "JumpNot", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "JmpList", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "Return", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "ReturnValue", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "ReturnFalse", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "ReturnTrue", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "SCoil", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "RCoil", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "PBox", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "NBox", TextCompare: false) == 0))
						{
							blnZuweisUswVorhanden = true;
						}
						if ((Operators.CompareString(xMLInfoNS3, "Sr", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "Rs", TextCompare: false) == 0))
						{
							blnUnzAnwVorhanden = true;
						}
						if (Operators.CompareString(Typ, "FB", TextCompare: false) == 0)
						{
							if (Operators.CompareString(xMLInfoNS3, "Sr", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible convert instruction SR  (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "Rs", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible convert instruction RS  (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "TP", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible convert instruction TP  (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "TON", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible convert instruction TON  (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "TOF", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible convert instruction TOF  (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "TONR", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible convert instruction TONR  (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "PContact", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible convert instruction --|P|--: Scan operand for positive signal edge   (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "NContact", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible convert instruction --|N|--: Scan operand for negative signal edge   (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "PCoil", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible convert instruction --(P)--: Set operand on positive signal edge   (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "NCoil", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible convert instruction --(N)--: Set operand on negative signal edge   (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "R_TRIG", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible convert instruction R_TRIG: Detect positive signal edge   (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "F_TRIG", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible convert instruction F_TRIG: Detect negative signal edge   (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "Gt", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " CMP> comparator operation not possible for diagnosis DiagAddOn (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "Ge", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " CMP>= comparator operation not possible for diagnosis DiagAddOn (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "Lt", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " CMP< comparator operation not possible for diagnosis DiagAddOn (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "Le", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " CMP<= comparator operation not possible for diagnosis DiagAddOn (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "Eq", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " CMP== comparator operation not possible for diagnosis DiagAddOn (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
							if (Operators.CompareString(xMLInfoNS3, "Ne", TextCompare: false) == 0)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " CMP<> comparator operation not possible for diagnosis DiagAddOn (DiagGen #211)";
								ErrorZielDatei.WriteLine(value);
							}
						}
						XmlNode node5 = xmlNodeList5[i - 1];
						string xMLInfoNS4 = GetXMLInfoNS(ref OurNSmgr, ref node5, "", strNS + ":TemplateValue", "Name", 1);
						string xMLInfoNS5 = GetXMLInfoNS(ref OurNSmgr, ref node5, "", strNS + ":TemplateValue", "Type", 1);
						string xMLInfoNS6 = GetXMLInfoNS(ref OurNSmgr, ref node5, "", strNS + ":TemplateValue", "Type", -1);
						string xMLInfoNS7 = GetXMLInfoNS(ref OurNSmgr, ref node5, "", strNS + ":Negated", "Name", 1);
						arrParts_strPartNegated_PinName[Conversions.ToInteger(xMLInfoNS)] = xMLInfoNS7;
						if (intPartsHoechsteUID < Conversions.ToInteger(xMLInfoNS))
						{
							intPartsHoechsteUID = Conversions.ToInteger(xMLInfoNS);
						}
						arrParts_strPartGate[Conversions.ToInteger(xMLInfoNS)] = xMLInfoNS3;
						arrParts_strPartGateOriginal[Conversions.ToInteger(xMLInfoNS)] = xMLInfoNS3;
						if ((Operators.CompareString(xMLInfoNS3, "Gt", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "Ge", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "Lt", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "Le", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "Eq", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS3, "Ne", TextCompare: false) == 0))
						{
							arrParts_strPartGate[Conversions.ToInteger(xMLInfoNS)] = "Contact";
						}
						arrParts_strPartTemplateValueName[Conversions.ToInteger(xMLInfoNS)] = xMLInfoNS4;
						arrParts_strPartTemplateValueType[Conversions.ToInteger(xMLInfoNS)] = xMLInfoNS5;
						arrParts_strPartTemplateValueTypeValue[Conversions.ToInteger(xMLInfoNS)] = xMLInfoNS6;
						if (Operators.CompareString(xMLInfoNS6, "", TextCompare: false) != 0)
						{
							bool flag = false;
							int num13 = Strings.Len(xMLInfoNS6);
							for (int j = 1; j <= num13; j++)
							{
								string left = Strings.Mid(xMLInfoNS6, j, 1);
								if (Operators.CompareString(left, Conversions.ToString(0), TextCompare: false) < 0 || Operators.CompareString(left, Conversions.ToString(9), TextCompare: false) > 0)
								{
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								arrParts_intPartTemplateValueIntValue[Conversions.ToInteger(xMLInfoNS)] = Conversions.ToInteger(xMLInfoNS6);
							}
						}
						text4 = "Part(" + Conversions.ToString(i) + ")  UId = " + xMLInfoNS + "  Name = " + xMLInfoNS3 + "  TemplateValue Name = " + xMLInfoNS4 + "  TemplateValue IntValue = " + xMLInfoNS6;
						if (blnDetailausgabe)
						{
							GUI.AddListboxDetail(text4, Clear: false);
						}
						InfoZielDatei.WriteLine(text4);
					}
					if (intFBNr == 1034)
					{
						intFBNr = intFBNr;
					}
					text3 = Conversions.ToString(22);
					num8 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node4, "", strNS + ":Access", "", 0));
					text4 = "Part Access.Count = " + Conversions.ToString(num8);
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
					int num14 = num8 - 1;
					for (int i = 0; i <= num14; i++)
					{
						XmlNode node6 = node4.SelectNodes(strNS + ":Access", OurNSmgr)[i];
						string text6 = "";
						string xMLInfoNS8 = GetXMLInfoNS(ref OurNSmgr, ref node4, "", strNS + ":Access", "UId", i + 1);
						GetXMLInfoNS(ref OurNSmgr, ref node4, "", strNS + ":Access", "Type", i + 1);
						string xMLInfoNS9 = GetXMLInfoNS(ref OurNSmgr, ref node4, "", strNS + ":Access", "Scope", i + 1);
						string text7 = GetXMLInfoNS(ref OurNSmgr, ref node4, strNS + ":Access", strNS + ":Address", "BitOffset", i + 1);
						string xMLInfoNS10 = GetXMLInfoNS(ref OurNSmgr, ref node4, strNS + ":Access", strNS + ":Address", "Area", i + 1);
						string xMLInfoNS11 = GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Constant", strNS + ":ConstantType", "", -1);
						string xMLInfoNS12 = GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Constant", strNS + ":ConstantValue", "", -1);
						string xMLInfoNS13 = GetXMLInfoNS(ref OurNSmgr, ref node6, "", strNS + ":Label", "Name", 1);
						int num15 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Symbol", strNS + ":Component", "", 0));
						string[] array = new string[num15 + 1];
						string text8 = "";
						string text9 = "";
						XmlNode node7 = node6.SelectSingleNode(strNS + ":Symbol", OurNSmgr);
						bool flag2 = false;
						int num16 = 0;
						int num17 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node7, "", strNS + ":Component", "", 0));
						for (int j = 1; j <= num17; j++)
						{
							string xMLInfoNS14 = GetXMLInfoNS(ref OurNSmgr, ref node7, "", strNS + ":Component", "SliceAccessModifier", j);
							if (Operators.CompareString(xMLInfoNS14, "", TextCompare: false) == 0)
							{
								continue;
							}
							flag2 = true;
							if (Operators.CompareString(Strings.Left(xMLInfoNS14, 1), "x", TextCompare: false) == 0)
							{
								num16 = Conversions.ToInteger(Strings.Right(xMLInfoNS14, Strings.Len(xMLInfoNS14) - 1));
								if (Operators.CompareString(text7, "", TextCompare: false) != 0)
								{
									Conversions.ToInteger(text7);
									text7 = Conversions.ToString(Conversions.ToInteger(text7) + num16);
								}
							}
							break;
						}
						int num18 = num15;
						for (int j = 1; j <= num18; j++)
						{
							string text10 = "";
							string text11 = "";
							string text12 = "";
							string text13 = "";
							string text14 = "";
							if (Operators.CompareString(xMLInfoNS8, "", TextCompare: false) != 0)
							{
								XmlNode node8 = node7.SelectNodes(strNS + ":Component", OurNSmgr)[j - 1];
								XmlNode node9 = node8.SelectSingleNode(strNS + ":Access", OurNSmgr);
								GetXMLInfoNS(ref OurNSmgr, ref node8, "", strNS + ":Access", "Scope", 1);
								GetXMLInfoNS(ref OurNSmgr, ref node9, "", strNS + ":Constant", "Name", 1);
								GetXMLInfoNS(ref OurNSmgr, ref node9, strNS + ":Constant", strNS + ":ConstantType", "", -1);
								text10 = GetXMLInfoNS(ref OurNSmgr, ref node9, strNS + ":Constant", strNS + ":ConstantValue", "", -1);
								int num19 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node8, "", strNS + ":Access", "", 0));
								int num20 = num19;
								for (int k = 1; k <= num20; k++)
								{
									XmlNode node10 = node8.SelectNodes(strNS + ":Access", OurNSmgr)[k - 1];
									if (Operators.CompareString(node10.Attributes[0].Name, "Scope", TextCompare: false) == 0)
									{
										text11 = node10.Attributes[0].InnerText;
									}
									text12 = GetXMLInfoNS(ref OurNSmgr, ref node10, "", strNS + ":Constant", "Name", 1);
									GetXMLInfoNS(ref OurNSmgr, ref node10, strNS + ":Constant", strNS + ":ConstantType", "", -1);
									text13 = GetXMLInfoNS(ref OurNSmgr, ref node10, strNS + ":Constant", strNS + ":ConstantValue", "", -1);
									GetXMLInfoNS(ref OurNSmgr, ref node10, strNS + ":Symbol", strNS + ":Component", "Name", 1);
									switch (text11)
									{
									case "LiteralConstant":
										text14 = ((k != 1) ? (text14 + "," + text13) : text13);
										break;
									case "GlobalConstant":
										text14 = ((k != 1) ? (text14 + "," + text12) : text12);
										break;
									case "LocalConstant":
										text14 = ((k != 1) ? (text14 + "," + text10) : text10);
										break;
									case "GlobalVariable":
										text14 = ((k != 1) ? (text14 + ", ") : " ");
										break;
									}
								}
							}
							string text15 = ((Operators.CompareString(text14, "", TextCompare: false) == 0) ? "" : ("[" + text14 + "]"));
							switch (j)
							{
							case 1:
								arrParts_strAccessSymbolName_Teil1[Conversions.ToInteger(xMLInfoNS8)] = GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Symbol", strNS + ":Component", "Name", j) + text15;
								arrParts_strAccessSymbolName_Anfang[Conversions.ToInteger(xMLInfoNS8)] = GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Symbol", strNS + ":Component", "Name", j) + text15;
								break;
							case 2:
								arrParts_strAccessSymbolName_Teil2[Conversions.ToInteger(xMLInfoNS8)] = GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Symbol", strNS + ":Component", "Name", j) + text15;
								arrParts_strAccessSymbolName_Rest[Conversions.ToInteger(xMLInfoNS8)] = GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Symbol", strNS + ":Component", "Name", j) + text15;
								break;
							case 3:
								arrParts_strAccessSymbolName_Teil3[Conversions.ToInteger(xMLInfoNS8)] = GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Symbol", strNS + ":Component", "Name", j) + text15;
								arrParts_strAccessSymbolName_Rest[Conversions.ToInteger(xMLInfoNS8)] = arrParts_strAccessSymbolName_Rest[Conversions.ToInteger(xMLInfoNS8)] + "." + GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Symbol", strNS + ":Component", "Name", j) + text15;
								break;
							default:
								arrParts_strAccessSymbolName_Rest[Conversions.ToInteger(xMLInfoNS8)] = arrParts_strAccessSymbolName_Rest[Conversions.ToInteger(xMLInfoNS8)] + "." + GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Symbol", strNS + ":Component", "Name", j) + text15;
								break;
							}
							array[j] = GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Symbol", strNS + ":Component", "Name", j);
							if (j > 1)
							{
								if (Operators.CompareString(xMLInfoNS9, "GlobalVariable", TextCompare: false) == 0)
								{
									text8 = ((j != 2) ? (text8 + "." + array[j] + text15) : ("\"" + text8 + "\"." + array[j] + text15));
									text9 = text9 + "." + array[j] + text15;
									text = "MehrfachGlobal";
								}
								else
								{
									text8 = text8 + "." + array[j] + text15;
									text9 = text8;
									text = "Mehrfach";
								}
							}
							else
							{
								text8 = array[j] + text15;
								text9 = text8;
								text = "Einfach";
							}
						}
						string xMLInfoNS15 = GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Symbol", strNS + ":Address", "Informative", 1);
						string text16 = GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Symbol", strNS + ":Address", "BitOffset", 1);
						if ((Operators.CompareString(text16, "", TextCompare: false) != 0) & flag2)
						{
							num21 = Conversions.ToInteger(text16);
							text16 = Conversions.ToString(num21 + num16);
						}
						string xMLInfoNS16 = GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Symbol", strNS + ":Address", "Type", 1);
						string xMLInfoNS17 = GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Symbol", strNS + ":Address", "Area", 1);
						string xMLInfoNS18 = GetXMLInfoNS(ref OurNSmgr, ref node6, strNS + ":Symbol", strNS + ":Address", "BlockNumber", 1);
						if (Operators.CompareString(xMLInfoNS17, "None", TextCompare: false) == 0)
						{
							arrlngFBInfoZ[137, 0] = arrlngFBInfoZ[137, 0] + 1;
							arrstrFBInfoZ[137, (int)arrlngFBInfoZ[137, 0]] = strFBNrNWNr;
							arrlngFBInfoZ[137, 0] = arrlngFBInfoZ[137, 0] + 1;
							arrstrFBInfoZ[137, (int)arrlngFBInfoZ[137, 0]] = text8;
							arrstrFBInfoZ[137, 0] = Conversions.ToString(arrlngFBInfoZ[137, 0]);
						}
						if (Operators.CompareString(xMLInfoNS8, "", TextCompare: false) != 0)
						{
							arrParts_strAccessType[Conversions.ToInteger(xMLInfoNS8)] = xMLInfoNS16;
							arrParts_strAccessScope[Conversions.ToInteger(xMLInfoNS8)] = xMLInfoNS9;
							arrParts_strAccessSymbolName[Conversions.ToInteger(xMLInfoNS8)] = text8;
							arrParts_strAccessSearchSymbolName[Conversions.ToInteger(xMLInfoNS8)] = text9;
							arrParts_strAccessLabelName[Conversions.ToInteger(xMLInfoNS8)] = xMLInfoNS13;
							arrParts_strAccess_Symbol_Address_Informative[Conversions.ToInteger(xMLInfoNS8)] = xMLInfoNS15;
							arrParts_strAccess_Symbol_Address_BitOffset[Conversions.ToInteger(xMLInfoNS8)] = text16;
							arrParts_strAccess_Symbol_Address_Type[Conversions.ToInteger(xMLInfoNS8)] = xMLInfoNS16;
							arrParts_strAccess_Symbol_Address_Area[Conversions.ToInteger(xMLInfoNS8)] = xMLInfoNS17;
							arrParts_strAccess_Symbol_Address_BlockNumber[Conversions.ToInteger(xMLInfoNS8)] = xMLInfoNS18;
							arrParts_strAccessSymbolNameKennung[Conversions.ToInteger(xMLInfoNS8)] = text;
							arrParts_strAccessConstantFormat[Conversions.ToInteger(xMLInfoNS8)] = xMLInfoNS11;
							arrParts_strAccessConstant[Conversions.ToInteger(xMLInfoNS8)] = xMLInfoNS12;
							arrParts_strAccessSymbolNameAbsolut[Conversions.ToInteger(xMLInfoNS8)] = "";
							if (Operators.CompareString(xMLInfoNS15, "true", TextCompare: false) == 0)
							{
								switch (xMLInfoNS17)
								{
								case "Input":
								{
									string text18;
									string text17;
									unchecked
									{
										text17 = Conversions.ToString(Conversions.ToInteger(text16) / 8);
										text18 = Conversions.ToString(Conversions.ToInteger(text16) % 8);
									}
									switch (xMLInfoNS16)
									{
									case "Bool":
										text17 = Strings.Mid("                                                                                ", 1, 7 - Strings.Len(text17)) + text17;
										text6 = "I" + text17 + "." + text18;
										break;
									case "Byte":
									case "Char":
									case "SInt":
									case "USInt":
										text17 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text17)) + text17;
										text6 = "IB" + text17;
										break;
									case "Word":
									case "Int":
									case "UInt":
									case "S5Time":
										text17 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text17)) + text17;
										text6 = "IW" + text17;
										break;
									case "DWord":
									case "DInt":
									case "UDInt":
									case "Real":
									case "Time":
										text17 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text17)) + text17;
										text6 = "ID" + text17;
										break;
									default:
										text6 = "";
										break;
									}
									arrParts_strAccessSymbolNameAbsolut[Conversions.ToInteger(xMLInfoNS8)] = text6;
									break;
								}
								case "Output":
								{
									string text18;
									string text17;
									unchecked
									{
										text17 = Conversions.ToString(Conversions.ToInteger(text16) / 8);
										text18 = Conversions.ToString(Conversions.ToInteger(text16) % 8);
									}
									switch (xMLInfoNS16)
									{
									case "Bool":
										text17 = Strings.Mid("                                                                                ", 1, 7 - Strings.Len(text17)) + text17;
										text6 = "Q" + text17 + "." + text18;
										break;
									case "Byte":
									case "Char":
									case "SInt":
									case "USInt":
										text17 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text17)) + text17;
										text6 = "QB" + text17;
										break;
									case "Word":
									case "Int":
									case "UInt":
									case "S5Time":
										text17 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text17)) + text17;
										text6 = "QW" + text17;
										break;
									case "DWord":
									case "DInt":
									case "UDInt":
									case "Real":
									case "Time":
										text17 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text17)) + text17;
										text6 = "QD" + text17;
										break;
									default:
										text6 = "";
										break;
									}
									arrParts_strAccessSymbolNameAbsolut[Conversions.ToInteger(xMLInfoNS8)] = text6;
									break;
								}
								case "Memory":
								{
									string text18;
									string text17;
									unchecked
									{
										text17 = Conversions.ToString(Conversions.ToInteger(text16) / 8);
										text18 = Conversions.ToString(Conversions.ToInteger(text16) % 8);
									}
									switch (xMLInfoNS16)
									{
									case "Bool":
										text17 = Strings.Mid("                                                                                ", 1, 7 - Strings.Len(text17)) + text17;
										text6 = "M" + text17 + "." + text18;
										break;
									case "Byte":
									case "Char":
									case "SInt":
									case "USInt":
										text17 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text17)) + text17;
										text6 = "MB" + text17;
										break;
									case "Word":
									case "Int":
									case "UInt":
									case "S5Time":
										text17 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text17)) + text17;
										text6 = "MW" + text17;
										break;
									case "DWord":
									case "DInt":
									case "UDInt":
									case "Real":
									case "Time":
										text17 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text17)) + text17;
										text6 = "MD" + text17;
										break;
									default:
										text6 = "";
										break;
									}
									arrParts_strAccessSymbolNameAbsolut[Conversions.ToInteger(xMLInfoNS8)] = text6;
									break;
								}
								case "DB":
								{
									string text18;
									string text17;
									unchecked
									{
										text17 = Conversions.ToString(Conversions.ToInteger(text16) / 8);
										text18 = Conversions.ToString(Conversions.ToInteger(text16) % 8);
									}
									switch (xMLInfoNS16)
									{
									case "Bool":
										text17 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text17)) + text17;
										text6 = "DB" + xMLInfoNS18 + ".DBX" + text17 + "." + text18;
										break;
									case "Byte":
									case "Char":
									case "SInt":
									case "USInt":
										text17 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text17)) + text17;
										text6 = "DB" + xMLInfoNS18 + ".DBB" + text17;
										break;
									case "Word":
									case "Int":
									case "UInt":
									case "S5Time":
										text17 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text17)) + text17;
										text6 = "DB" + xMLInfoNS18 + ".DBW" + text17;
										break;
									case "DWord":
									case "DInt":
									case "UDInt":
									case "Real":
									case "Time":
										text17 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text17)) + text17;
										text6 = "DB" + xMLInfoNS18 + ".DBD" + text17;
										break;
									default:
										text6 = "";
										break;
									}
									arrParts_strAccessSymbolNameAbsolut[Conversions.ToInteger(xMLInfoNS8)] = text6;
									break;
								}
								case "Timer":
									if (Operators.CompareString(xMLInfoNS16, "Timer", TextCompare: false) == 0)
									{
										string text17 = Strings.Mid("                                                                                ", 1, 7 - Strings.Len(text16)) + text16;
										text6 = "T" + text17;
									}
									else
									{
										text6 = "";
									}
									arrParts_strAccessSymbolNameAbsolut[Conversions.ToInteger(xMLInfoNS8)] = text6;
									break;
								case "Counter":
									if (Operators.CompareString(xMLInfoNS16, "Counter", TextCompare: false) == 0)
									{
										string text17 = Strings.Mid("                                                                                ", 1, 7 - Strings.Len(text16)) + text16;
										text6 = "C" + text17;
									}
									else
									{
										text6 = "";
									}
									arrParts_strAccessSymbolNameAbsolut[Conversions.ToInteger(xMLInfoNS8)] = text6;
									break;
								}
								Operators.CompareString(Typ, "FB", TextCompare: false);
							}
							if (Operators.CompareString(Typ, "FB", TextCompare: false) == 0 && Operators.CompareString(xMLInfoNS9, "LocalVariable", TextCompare: false) == 0)
							{
								int num22 = Information.UBound(arrstrFBStaticAddressAbsolut);
								for (int j = 0; j <= num22; j++)
								{
									if (Operators.CompareString(arrstrFBStaticName[j], text8, TextCompare: false) == 0)
									{
										_ = arrstrFBStaticAddressAbsolut[j];
									}
								}
							}
						}
						text4 = "Part(" + Conversions.ToString(i) + "):  UId" + xMLInfoNS8 + " ; Scope=" + xMLInfoNS9 + " ; Type= " + xMLInfoNS16 + " ; Address_Bitoffset= " + text7 + " ; Address_Area=" + xMLInfoNS10 + " ; ComponetName=" + text8 + " ; Constant Format=" + xMLInfoNS11 + " ; Constant=" + xMLInfoNS12;
						if (blnDetailausgabe)
						{
							GUI.AddListboxDetail(text4, Clear: false);
						}
						InfoZielDatei.WriteLine(text4);
					}
					num8 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node4, "", strNS + ":Call", "", 0));
					text4 = "Call.Count = " + Conversions.ToString(num8);
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
					XmlNodeList xmlNodeList6 = node4.SelectNodes(strNS + ":Call", OurNSmgr);
					int num23 = num8 - 1;
					for (int i = 0; i <= num23; i++)
					{
						XmlNode node11 = xmlNodeList6[i];
						string xMLInfoNS = node11.Attributes[0].Value;
						arrParts_strCall_CallInfo_Name[Conversions.ToInteger(xMLInfoNS)] = GetXMLInfoNS(ref OurNSmgr, ref node11, "", strNS + ":CallInfo", "Name", 1);
						arrParts_strCall_CallInfo_BlockType[Conversions.ToInteger(xMLInfoNS)] = GetXMLInfoNS(ref OurNSmgr, ref node11, "", strNS + ":CallInfo", "BlockType", 1);
						arrParts_strCall_CallInfo_IntegerAttribute_Name[Conversions.ToInteger(xMLInfoNS)] = GetXMLInfoNS(ref OurNSmgr, ref node11, strNS + ":CallInfo", strNS + ":IntegerAttribute", "Name", 1);
						arrParts_strCall_CallInfo_IntegerAttribute_Informative[Conversions.ToInteger(xMLInfoNS)] = GetXMLInfoNS(ref OurNSmgr, ref node11, strNS + ":CallInfo", strNS + ":IntegerAttribute", "Informative", 1);
						arrParts_strCall_CallInfo_IntegerAttribute_Blocknumber[Conversions.ToInteger(xMLInfoNS)] = GetXMLInfoNS(ref OurNSmgr, ref node11, strNS + ":CallInfo", strNS + ":IntegerAttribute", "Informative", -1);
						XmlNode node12 = node11.SelectNodes(strNS + ":CallInfo", OurNSmgr)[0];
						int num15 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node12, "", strNS + ":Parameter", "", 0));
						blnZuweisUswVorhanden = true;
						XmlNodeList xmlNodeList7 = node12.SelectNodes(strNS + ":Parameter", OurNSmgr);
						int num24 = xmlNodeList7.Count - 1;
						for (int j = 0; j <= num24; j++)
						{
							XmlNode xmlNode = xmlNodeList7[j];
							arrParts_strCall_Parameter_Name[Conversions.ToInteger(xMLInfoNS), j] = "";
							arrParts_strCall_Parameter_Type[Conversions.ToInteger(xMLInfoNS), j] = "";
							arrParts_strCall_Parameter_Section[Conversions.ToInteger(xMLInfoNS), j] = "";
							int num25 = xmlNode.Attributes.Count - 1;
							for (int k = 0; k <= num25; k++)
							{
								string name = xmlNode.Attributes[k].Name;
								string value2 = xmlNode.Attributes[k].Value;
								switch (name)
								{
								case "Name":
									arrParts_strCall_Parameter_Name[Conversions.ToInteger(xMLInfoNS), j] = value2;
									break;
								case "Type":
									arrParts_strCall_Parameter_Type[Conversions.ToInteger(xMLInfoNS), j] = value2;
									break;
								case "Section":
									arrParts_strCall_Parameter_Section[Conversions.ToInteger(xMLInfoNS), j] = value2;
									break;
								}
							}
							if (j >= intArraySize2 - 1)
							{
								break;
							}
						}
					}
				}
				text3 = Conversions.ToString(23);
				num21 = 0;
				do
				{
					num21++;
				}
				while (Operators.CompareString(arrParts_strPartGate[num21], null, TextCompare: false) != 0);
				arrParts_strPartGate[num21] = "A_BRACK";
				intIndex_strPartGate_UndKlammerAuf = num21;
				num21 = 0;
				do
				{
					num21++;
				}
				while (Operators.CompareString(arrParts_strPartGate[num21], null, TextCompare: false) != 0);
				arrParts_strPartGate[num21] = "BRACKET";
				intIndex_strPartGate_KlammerZu = num21;
				num21 = 0;
				do
				{
					num21++;
				}
				while (Operators.CompareString(arrParts_strPartGate[num21], null, TextCompare: false) != 0);
				arrParts_strPartGate[num21] = "LADAUX_out";
				intIndex_strPartGate_LADAUXout = num21;
				num21 = 0;
				do
				{
					num21++;
				}
				while (Operators.CompareString(arrParts_strPartGate[num21], null, TextCompare: false) != 0);
				arrParts_strPartGate[num21] = "LADAUX_in";
				intIndex_strPartGate_LADAUXin = num21;
				num21 = 0;
				do
				{
					num21++;
				}
				while (Operators.CompareString(arrParts_strPartGate[num21], null, TextCompare: false) != 0);
				arrParts_strPartGate[num21] = "DeleteAwlLine";
				intIndex_strPartGate_DeleteAwlLine = num21;
				num21 = 0;
				do
				{
					num21++;
				}
				while (Operators.CompareString(arrParts_strPartGate[num21], null, TextCompare: false) != 0);
				arrParts_strPartGate[num21] = "1Contact";
				intIndex_strPartGate_1Contact = num21;
				text3 = Conversions.ToString(3);
				XmlNodeList xmlNodeList8 = nodeNW.SelectNodes(strNS + ":Wires", OurNSmgr);
				text4 = " ";
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text4, Clear: false);
				}
				InfoZielDatei.WriteLine(text4);
				text4 = "Wires.Count = " + Conversions.ToString(xmlNodeList8.Count);
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text4, Clear: false);
				}
				InfoZielDatei.WriteLine(text4);
				int num26 = xmlNodeList8.Count - 1;
				for (num3 = 0; num3 <= num26; num3++)
				{
					XmlNode node13 = xmlNodeList8[num3];
					int num15 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node13, "", strNS + ":Wire", "", 0));
					text4 = "Wire.Count = " + Conversions.ToString(num15);
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text4, Clear: false);
					}
					InfoZielDatei.WriteLine(text4);
					int num27 = num15 - 1;
					for (int i = 0; i <= num27; i++)
					{
						XmlNode node14 = node13.SelectNodes(strNS + ":Wire", OurNSmgr)[i];
						bool flag3 = false;
						bool flag4 = false;
						num = 0;
						int num19 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node14, "", strNS + ":IdentCon", "", 0));
						int num28 = num19;
						for (int j = 1; j <= num28; j++)
						{
							text2 = GetXMLInfoNS(ref OurNSmgr, ref node14, "", strNS + ":IdentCon", "UId", j);
							text4 = "Wire(" + Conversions.ToString(i + 1) + ") Identcon:  UId = " + text2;
							if (blnDetailausgabe)
							{
								GUI.AddListboxDetail(text4, Clear: false);
							}
							InfoZielDatei.WriteLine(text4);
						}
						num19 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node14, "", strNS + ":NameCon", "", 0));
						int num29 = num19;
						for (int j = 1; j <= num29; j++)
						{
							string xMLInfoNS = GetXMLInfoNS(ref OurNSmgr, ref node14, "", strNS + ":NameCon", "UId", j);
							string xMLInfoNS19 = GetXMLInfoNS(ref OurNSmgr, ref node14, "", strNS + ":NameCon", "Name", j);
							if (Conversions.ToInteger(arrWires_strNameCon_Name[Conversions.ToInteger(xMLInfoNS), 0]) < intArraySize2 - 2)
							{
								arrWires_strNameCon_Name[Conversions.ToInteger(xMLInfoNS), 0] = Conversions.ToString(Conversions.ToInteger(arrWires_strNameCon_Name[Conversions.ToInteger(xMLInfoNS), 0]) + 1);
								arrWires_strNameCon_Name[Conversions.ToInteger(xMLInfoNS), Conversions.ToInteger(arrWires_strNameCon_Name[Conversions.ToInteger(xMLInfoNS), 0])] = xMLInfoNS19;
								arrWires_strIdentCon_UID[Conversions.ToInteger(xMLInfoNS), Conversions.ToInteger(arrWires_strNameCon_Name[Conversions.ToInteger(xMLInfoNS), 0])] = text2;
							}
							text4 = "Wire(" + Conversions.ToString(i + 1) + ") Partcon(" + Conversions.ToString(j) + "):  UId = " + xMLInfoNS + "  Name = " + xMLInfoNS19;
							InfoZielDatei.WriteLine(text4);
							if (blnDetailausgabe)
							{
								GUI.AddListboxDetail(text4, Clear: false);
							}
							num21 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node14, "", strNS + ":Powerrail", "", 0));
							arrWires_intPartConUID_Powerrail_Count[Conversions.ToInteger(xMLInfoNS)] = num21;
							if (num21 > 0)
							{
								if (!flag4)
								{
									flag4 = true;
									intletzterIndex_ArrWirePowerRail = 2L;
									flag3 = true;
									num = Conversions.ToInteger(xMLInfoNS);
									arrWires_intPartConUID_Out_CountIn[Conversions.ToInteger(xMLInfoNS)] = num19;
									intletzterIndex_ArrWireOut++;
									intStartIndex_arrWireOutPowerRail = intletzterIndex_ArrWireOut;
									arrWireOut[0] = intletzterIndex_ArrWireOut;
									arrWireOut[(int)intletzterIndex_ArrWireOut] = Conversions.ToInteger(xMLInfoNS);
									intletzterIndex_ArrWireOut++;
									arrWireOut[0] = intletzterIndex_ArrWireOut;
									intletzterIndex_ArrWireOutAnzahl = intletzterIndex_ArrWireOut;
									arrWireOut[(int)intletzterIndex_ArrWireOut] = arrWires_intPartConUID_Out_CountIn[Conversions.ToInteger(xMLInfoNS)];
									intletzterIndex_ArrWireOut++;
									arrWireOut[0] = intletzterIndex_ArrWireOut;
								}
								text4 = "Wire(" + Conversions.ToString(i + 1) + ") Partcon(" + Conversions.ToString(j) + "):  Powerrail = Ja";
								InfoZielDatei.WriteLine(text4);
								if (blnDetailausgabe)
								{
									GUI.AddListboxDetail(text4, Clear: false);
								}
							}
							string text19 = xMLInfoNS19;
							if (Strings.Len(xMLInfoNS19) >= 2 && Operators.CompareString(Strings.Left(xMLInfoNS19, 2), "in", TextCompare: false) == 0)
							{
								text19 = "in";
							}
							if (Strings.Len(xMLInfoNS19) >= 4 && Operators.CompareString(Strings.Left(xMLInfoNS19, 4), "dest", TextCompare: false) == 0)
							{
								text19 = "dest";
							}
							switch (text19)
							{
							case "operand":
							case "label":
							case "bit":
								arrWires_intPartConUID_Operand[Conversions.ToInteger(xMLInfoNS)] = Conversions.ToInteger(text2);
								break;
							case "out":
								flag3 = true;
								num = Conversions.ToInteger(xMLInfoNS);
								arrWires_intPartConUID_Out_CountIn[Conversions.ToInteger(xMLInfoNS)] = num19 - 1;
								intletzterIndex_ArrWireOut++;
								arrWireOut[0] = intletzterIndex_ArrWireOut;
								arrWireOutStartIndex[Conversions.ToInteger(xMLInfoNS)] = intletzterIndex_ArrWireOut;
								arrWireOut[(int)intletzterIndex_ArrWireOut] = Conversions.ToInteger(xMLInfoNS);
								intletzterIndex_ArrWireOut++;
								arrWireOut[0] = intletzterIndex_ArrWireOut;
								intletzterIndex_ArrWireOutAnzahl = intletzterIndex_ArrWireOut;
								arrWireOut[(int)intletzterIndex_ArrWireOut] = arrWires_intPartConUID_Out_CountIn[Conversions.ToInteger(xMLInfoNS)];
								intletzterIndex_ArrWireOut++;
								arrWireOut[0] = intletzterIndex_ArrWireOut;
								break;
							case "out1":
								arrWires_intPartConUID_Out1_IdentCon[Conversions.ToInteger(xMLInfoNS)] = Conversions.ToInteger(text2);
								break;
							case "in":
							case "en":
							case "pre":
							{
								arrWires_strPartConPinName[Conversions.ToInteger(xMLInfoNS)] = text19;
								if (flag3)
								{
									intPartConOut_ListeIn_letzterEintrag++;
									arrWires_intPartConOut_ListeIn[(int)intPartConOut_ListeIn_letzterEintrag] = Conversions.ToInteger(xMLInfoNS);
									arrWires_intPartConUID_Vorgaenger[Conversions.ToInteger(xMLInfoNS)] = num;
									arrWires_strPartConPinName_InNr[num] = xMLInfoNS19;
									intletzterIndex_ArrWireOut++;
									arrWireOut[0] = intletzterIndex_ArrWireOut;
									arrWireOut[(int)intletzterIndex_ArrWireOut] = Conversions.ToInteger(xMLInfoNS);
									if (flag4)
									{
										intPartConPowerRail_ListeIn_letzterEintrag++;
										intletzterIndex_ArrWirePowerRail++;
										arrWirePowerRail[0] = intletzterIndex_ArrWirePowerRail;
										arrWirePowerRail[1] = arrWirePowerRail[1] + 1;
										arrWirePowerRail[(int)intletzterIndex_ArrWirePowerRail] = Conversions.ToInteger(xMLInfoNS);
									}
								}
								else if (flag4)
								{
									intPartConPowerRail_ListeIn_letzterEintrag++;
									intletzterIndex_ArrWirePowerRail++;
									arrWirePowerRail[0] = intletzterIndex_ArrWirePowerRail;
									arrWirePowerRail[1] = arrWirePowerRail[1] + 1;
									arrWirePowerRail[(int)intletzterIndex_ArrWirePowerRail] = Conversions.ToInteger(xMLInfoNS);
								}
								else
								{
									arrWires_intPartConUID_In_IdentCon[Conversions.ToInteger(xMLInfoNS)] = Conversions.ToInteger(text2);
								}
								if (Operators.CompareString(text19, "en", TextCompare: false) != 0)
								{
									break;
								}
								int num30 = xmlNodeList8.Count - 1;
								for (int k = 0; k <= num30; k++)
								{
									XmlNode xmlNode2 = xmlNodeList8[k];
									int num31 = num15 - 1;
									for (int l = 0; l <= num31; l++)
									{
										XmlNode node15 = xmlNode2.SelectNodes(strNS + ":Wire", OurNSmgr)[l];
										num19 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node15, "", strNS + ":NameCon", "", 0));
										if (num19 < 2)
										{
											continue;
										}
										GetXMLInfoNS(ref OurNSmgr, ref node15, "", strNS + ":NameCon", "UId", 1);
										string xMLInfoNS20 = GetXMLInfoNS(ref OurNSmgr, ref node15, "", strNS + ":NameCon", "Name", 1);
										if (!((Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node15, "", strNS + ":NameCon", "UId", 1)) == arrWireOut[(int)intletzterIndex_ArrWireOut]) & (Operators.CompareString(xMLInfoNS20, "eno", TextCompare: false) == 0)))
										{
											continue;
										}
										string xMLInfoNS21 = GetXMLInfoNS(ref OurNSmgr, ref node15, "", strNS + ":NameCon", "UId", 2);
										string xMLInfoNS22 = GetXMLInfoNS(ref OurNSmgr, ref node15, "", strNS + ":NameCon", "Name", 2);
										if (!((Operators.CompareString(Strings.Left(xMLInfoNS22, 2), "in", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(xMLInfoNS22, 2), "en", TextCompare: false) == 0)))
										{
											continue;
										}
										intletzterIndex_ArrWireOut++;
										arrWireOut[0] = intletzterIndex_ArrWireOut;
										arrWireOut[(int)intletzterIndex_ArrWireOut] = Conversions.ToInteger(xMLInfoNS21);
										arrWireOut[(int)intletzterIndex_ArrWireOutAnzahl] = arrWireOut[(int)intletzterIndex_ArrWireOutAnzahl] + 1;
										if (num19 >= 3)
										{
											int num32 = num19;
											for (int m = 3; m <= num32; m++)
											{
												xMLInfoNS21 = GetXMLInfoNS(ref OurNSmgr, ref node15, "", strNS + ":NameCon", "UId", m);
												xMLInfoNS22 = GetXMLInfoNS(ref OurNSmgr, ref node15, "", strNS + ":NameCon", "Name", m);
												if (Operators.CompareString(Strings.Left(xMLInfoNS22, 2), "in", TextCompare: false) == 0)
												{
													intletzterIndex_ArrWireOut++;
													arrWireOut[0] = intletzterIndex_ArrWireOut;
													arrWireOut[(int)intletzterIndex_ArrWireOut] = Conversions.ToInteger(xMLInfoNS21);
													arrWireOut[(int)intletzterIndex_ArrWireOutAnzahl] = arrWireOut[(int)intletzterIndex_ArrWireOutAnzahl] + 1;
												}
											}
										}
										xMLInfoNS21 = GetXMLInfoNS(ref OurNSmgr, ref node15, "", strNS + ":NameCon", "UId", 2);
										xMLInfoNS22 = GetXMLInfoNS(ref OurNSmgr, ref node15, "", strNS + ":NameCon", "Name", 2);
										if ((Operators.CompareString(arrParts_strPartGate[Conversions.ToInteger(xMLInfoNS21)], "Contact", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[Conversions.ToInteger(xMLInfoNS21)], "Jump", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[Conversions.ToInteger(xMLInfoNS21)], "JumpNot", TextCompare: false) == 0))
										{
											intletzterIndex_ArrWireOut++;
											arrWireOut[0] = intletzterIndex_ArrWireOut;
											arrWireOutStartIndex[Conversions.ToInteger(xMLInfoNS)] = intletzterIndex_ArrWireOut;
											arrWireOut[(int)intletzterIndex_ArrWireOut] = Conversions.ToInteger(xMLInfoNS);
											intletzterIndex_ArrWireOut++;
											arrWireOut[0] = intletzterIndex_ArrWireOut;
											intletzterIndex_ArrWireOutAnzahl = intletzterIndex_ArrWireOut;
											arrWireOut[(int)intletzterIndex_ArrWireOut] = 1L;
											intletzterIndex_ArrWireOutAnzahlENO = intletzterIndex_ArrWireOut;
											intletzterIndex_ArrWireOut++;
											arrWireOut[0] = intletzterIndex_ArrWireOut;
											intletzterIndex_ArrWireOut++;
											arrWireOut[0] = intletzterIndex_ArrWireOut;
											arrWireOut[(int)intletzterIndex_ArrWireOut] = Conversions.ToLong(xMLInfoNS21);
										}
										if (num19 < 3)
										{
											continue;
										}
										int num33 = num19;
										for (int m = 3; m <= num33; m++)
										{
											xMLInfoNS21 = GetXMLInfoNS(ref OurNSmgr, ref node15, "", strNS + ":NameCon", "UId", m);
											xMLInfoNS22 = GetXMLInfoNS(ref OurNSmgr, ref node15, "", strNS + ":NameCon", "Name", m);
											if (Operators.CompareString(Strings.Left(xMLInfoNS22, 2), "in", TextCompare: false) == 0)
											{
												intletzterIndex_ArrWireOut++;
												arrWireOut[0] = intletzterIndex_ArrWireOut;
												arrWireOut[(int)intletzterIndex_ArrWireOut] = Conversions.ToInteger(xMLInfoNS21);
												arrWireOut[(int)intletzterIndex_ArrWireOutAnzahlENO] = arrWireOut[(int)intletzterIndex_ArrWireOutAnzahlENO] + 1;
											}
										}
									}
								}
								break;
							}
							case "k":
								arrWires_intPartConUID_K_IdentCon[Conversions.ToInteger(xMLInfoNS)] = Conversions.ToInteger(text2);
								break;
							case "dest":
								num21 = ((Strings.Len(xMLInfoNS19) > 4) ? Conversions.ToInteger(Strings.Mid(xMLInfoNS19, 5, Strings.Len(xMLInfoNS19) - 4)) : 0);
								arrWires_intPartConUID_Dest_IdentCon[num21] = Conversions.ToInteger(text2);
								break;
							}
							if (Operators.CompareString(xMLInfoNS19, "in1", TextCompare: false) != 0)
							{
								if (Operators.CompareString(xMLInfoNS19, "in2", TextCompare: false) == 0)
								{
									arrWires_intPartConUID_In2_IdentCon[Conversions.ToInteger(xMLInfoNS)] = Conversions.ToInteger(text2);
								}
							}
							else
							{
								arrWires_intPartConUID_In1_IdentCon[Conversions.ToInteger(xMLInfoNS)] = Conversions.ToInteger(text2);
							}
							int num34 = xmlNodeList8.Count - 1;
							for (int k = 0; k <= num34; k++)
							{
								XmlNode xmlNode3 = xmlNodeList8[k];
								int num35 = num15 - 1;
								for (int l = 0; l <= num35; l++)
								{
									XmlNode node16 = xmlNode3.SelectNodes(strNS + ":Wire", OurNSmgr)[l];
									num19 = Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node16, "", strNS + ":NameCon", "", 0));
									if (num19 < 2)
									{
										continue;
									}
									GetXMLInfoNS(ref OurNSmgr, ref node16, "", strNS + ":NameCon", "UId", 1);
									string xMLInfoNS20 = GetXMLInfoNS(ref OurNSmgr, ref node16, "", strNS + ":NameCon", "Name", 1);
									if ((Conversions.ToInteger(GetXMLInfoNS(ref OurNSmgr, ref node16, "", strNS + ":NameCon", "UId", 1)) == arrWireOut[(int)intletzterIndex_ArrWireOut]) & (Operators.CompareString(xMLInfoNS20, "out", TextCompare: false) == 0))
									{
										string xMLInfoNS21 = GetXMLInfoNS(ref OurNSmgr, ref node16, "", strNS + ":NameCon", "UId", 2);
										string xMLInfoNS22 = GetXMLInfoNS(ref OurNSmgr, ref node16, "", strNS + ":NameCon", "Name", 2);
										arrParts_intPartGateOutInUID[(int)arrWireOut[(int)intletzterIndex_ArrWireOut]] = Conversions.ToInteger(xMLInfoNS21);
										if ((Strings.Len(xMLInfoNS22) >= 3) & (Operators.CompareString(Strings.Left(xMLInfoNS22, 2), "in", TextCompare: false) == 0))
										{
											arrParts_intPartGateOutInLfdNr[(int)arrWireOut[(int)intletzterIndex_ArrWireOut]] = Conversions.ToInteger(Strings.Mid(xMLInfoNS22, 3, Strings.Len(xMLInfoNS22) - 2));
											num19 = num19;
										}
										else
										{
											arrParts_intPartGateOutInLfdNr[1] = 0;
										}
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text4 = "Error: 211," + text3 + "," + Conversions.ToString(intFBNr) + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text4, Clear: false);
				}
				GUI.AddListBoxStatus(text4, Clear: false);
				InfoZielDatei.WriteLine(text4);
				strFehlerTextKOPnichtUebersetzbar = "Error 211";
				string value = "-----------------------------------------------------";
				InfoZielDatei.WriteLine(value);
				value = "Abort: generating STL-Code FB/FC " + strFBNrNWNr + " network " + Conversions.ToString(NWNr) + " not possible (DiagGen #211)";
				InfoZielDatei.WriteLine(value);
				if (Operators.CompareString(Typ, "FB", TextCompare: false) == 0)
				{
					value = "-----------------------------------------------------";
					ErrorZielDatei.WriteLine(value);
					value = "Abort: generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible (DiagGen #211)";
					ErrorZielDatei.WriteLine(value);
				}
				result = Conversions.ToString(Value: false);
				ProjectData.ClearProjectError();
				goto IL_4574;
			}
			result = Conversions.ToString(Value: true);
			goto IL_4574;
		}
		IL_4574:
		return result;
	}

	private string listAwlLines_LADClassic(ref StreamWriter InfoZielDatei, ref StreamWriter LogZielDatei, ref StreamWriter ErrorZielDatei, int FBNr, int NWNr, string Typ)
	{
		string text = null;
		int[,] array = new int[2, 2];
		int[,] array2 = new int[2, 2];
		string text2 = null;
		string result;
		checked
		{
			try
			{
				if (!((arrWireOut[0] > 0) & blnZuweisUswVorhanden))
				{
					goto IL_2cdc;
				}
				text2 = Conversions.ToString(0);
				int num = 1;
				while (arrWireOut[num] != 0L)
				{
					num = (int)(num + arrWireOut[num + 1] + 3);
					if ((Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num]], "Coil", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num + 3]], "Contact", TextCompare: false) == 0))
					{
						arrParts_strPartGateKonnektor[(int)arrWireOut[num]] = "Konnektor";
					}
				}
				num = (int)intStartIndex_arrWireOutPowerRail;
				int num2 = 0;
				array = new int[1001, 11];
				array2 = new int[1001, 11];
				int num3 = 0;
				int num4 = (int)arrWireOut[num + 1];
				int i;
				for (i = 1; i <= num4; i++)
				{
					int num5 = (int)arrWireOutStartIndex[(int)arrWireOut[num + 2 + i]];
					if (num5 != 0)
					{
						do
						{
							int num6 = (int)arrWireOut[num5 + 3];
							string left;
							if (Strings.Len(arrParts_strPartGate[num6]) < 6)
							{
								left = arrParts_strPartGate[num6];
							}
							else
							{
								left = ((Operators.CompareString(Strings.Left(arrParts_strPartGate[num6], 6), "Return", TextCompare: false) != 0) ? arrParts_strPartGate[num6] : Strings.Left(arrParts_strPartGate[num6], 6));
							}
							if ((Operators.CompareString(arrParts_strPartGate[num6], "Coil", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num6], "SCoil", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num6], "RCoil", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num6], "PBox", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num6], "NBox", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num6], "Move", TextCompare: false) == 0) | (Operators.CompareString(left, "Return", TextCompare: false) == 0))
							{
								arrWireOutEndeCoilUID[num + 2 + i] = num6;
								break;
							}
							num5 = (int)arrWireOutStartIndex[num6];
						}
						while (num5 != 0);
					}
					else
					{
						string left;
						if (Strings.Len(arrParts_strPartGate[(int)arrWireOut[num + 2 + i]]) < 6)
						{
							left = arrParts_strPartGate[(int)arrWireOut[num + 2 + i]];
						}
						else
						{
							left = ((Operators.CompareString(Strings.Left(arrParts_strPartGate[(int)arrWireOut[num + 2 + i]], 6), "Return", TextCompare: false) != 0) ? arrParts_strPartGate[(int)arrWireOut[num + 2 + i]] : Strings.Left(arrParts_strPartGate[(int)arrWireOut[num + 2 + i]], 6));
						}
						if ((Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num + 2 + i]], "Coil", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num + 2 + i]], "SCoil", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num + 2 + i]], "RCoil", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num + 2 + i]], "PBox", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num + 2 + i]], "NBox", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num + 2 + i]], "Move", TextCompare: false) == 0) | (Operators.CompareString(left, "Return", TextCompare: false) == 0))
						{
							arrWireOutEndeCoilUID[num + 2 + i] = arrWireOut[num + 2 + i];
						}
					}
				}
				text2 = Conversions.ToString(5);
				int num7 = 0;
				int num8 = 0;
				int num9 = intPartsHoechsteUID;
				for (i = 0; i <= num9; i++)
				{
					if (Operators.CompareString(arrParts_strPartGate[i], null, TextCompare: false) != 0)
					{
						num7++;
						if (Operators.CompareString(arrParts_strPartGate[i], "O", TextCompare: false) == 0)
						{
							num8++;
						}
					}
				}
				num7 = (int)(num7 + arrWirePowerRail[1]);
				arrWireOutInOrUID = new long[num7 + 1, num8 + 3 + 1];
				arrWireOutInOrInLfdNr = new long[num7 + 1, num8 + 3 + 1];
				arrWireOutInOrUIDBracket = new long[num7 + 1, num8 + 3 + 1];
				arrWireOutInOrInLfdNrBracket = new long[num7 + 1, num8 + 3 + 1];
				arrWireOutInOrUIDAwlABrack = new long[num7 + 1, num8 + 3 + 1];
				arrWireOutInOrInLfdNrAwlABrack = new long[num7 + 1, num8 + 3 + 1];
				arrWireOutInOrUIDAwlABrackBracket = new long[num7 + 1, num8 + 3 + 1];
				arrWireOutInOrLfdNrAwlABrackBracket = new long[num7 + 1, num8 + 3 + 1];
				arrWireOutInOrUIDZaehlerAwlABrack = new long[10001];
				int num10 = 0;
				int num11 = 0;
				num10 = 0;
				num11 = 0;
				int num12 = (int)intStartIndex_arrWireOutPowerRail;
				int num13 = 0;
				int num14 = 0;
				while (true)
				{
					if (arrWireOut[num12 + 1] > 1)
					{
						text2 = Conversions.ToString(6);
						int num15 = num12 + 3;
						int num16 = (int)(num12 + 2 + arrWireOut[num12 + 1]);
						for (i = num15; i <= num16; i++)
						{
							num10++;
							arrWireOutInOrUID[0, 1] = num10;
							arrWireOutInOrInLfdNr[0, 1] = num10;
							if (num12 == intStartIndex_arrWireOutPowerRail)
							{
								arrWireOutInOrUID[num10, 1] = 0L;
								arrWireOutInOrInLfdNr[num10, 1] = 0L;
							}
							else
							{
								arrWireOutInOrUID[num10, 1] = arrWireOut[num12];
								arrWireOutInOrInLfdNr[num10, 1] = arrWireOut[num12];
							}
							arrWireOutInOrUID[num10, 2] = arrWireOut[i];
							arrWireOutInOrInLfdNr[num10, 2] = arrWireOut[i];
							num11 = 2;
							arrWireOutInOrUID[num10, 0] = num11;
							num14 = num13;
							num13 = (int)arrWireOut[i];
							do
							{
								if (Operators.CompareString(arrParts_strPartGate[num13], "O", TextCompare: false) == 0)
								{
									num11++;
									arrWireOutInOrUID[num10, 0] = num11;
									arrWireOutInOrUID[num10, num11] = num13;
									arrWireOutInOrInLfdNr[num10, 0] = num11;
									arrWireOutInOrInLfdNr[num10, num11] = arrParts_intPartGateOutInLfdNr[num14];
								}
								if (!((arrWireOutStartIndex[num13] > 0) | (num13 == 0)))
								{
									break;
								}
								num14 = num13;
								num13 = (int)arrWireOut[(int)(arrWireOutStartIndex[num13] + 3)];
							}
							while (!((num14 == 0) & (num13 == 0)));
						}
						num12 = (int)(num12 + arrWireOut[num12 + 1] + 3);
						if (num12 >= arrWireOut[0])
						{
							break;
						}
					}
					else
					{
						num12 = (int)(num12 + arrWireOut[num12 + 1] + 3);
						if (num12 >= arrWireOut[0])
						{
							break;
						}
					}
				}
				num10 = 0;
				num11 = 0;
				num12 = (int)intStartIndex_arrWireOutPowerRail;
				num13 = 0;
				num14 = 0;
				int num28 = default;
				int num52 = default;
				while (true)
				{
					if (arrWireOut[num12 + 1] > 1)
					{
						text2 = Conversions.ToString(7);
						int num17 = num12 + 3;
						int num18 = (int)(num12 + 2 + arrWireOut[num12 + 1]);
						for (i = num17; i <= num18; i++)
						{
							num10++;
							arrWireOutInOrUIDBracket[0, 1] = num10;
							arrWireOutInOrInLfdNrBracket[0, 1] = num10;
							if (num12 == intStartIndex_arrWireOutPowerRail)
							{
								arrWireOutInOrUIDBracket[num10, 1] = 0L;
								arrWireOutInOrInLfdNrBracket[num10, 1] = 0L;
							}
							else
							{
								arrWireOutInOrUIDBracket[num10, 1] = arrWireOut[num12];
								arrWireOutInOrInLfdNrBracket[num10, 1] = arrWireOut[num12];
							}
							arrWireOutInOrUIDBracket[num10, 2] = arrWireOut[i];
							arrWireOutInOrInLfdNrBracket[num10, 2] = arrWireOut[i];
							num11 = 2;
							arrWireOutInOrUIDBracket[num10, 0] = num11;
							num14 = num13;
							num13 = (int)arrWireOut[i];
							long num19 = 0L;
							bool flag = false;
							do
							{
								num19++;
								if (num19 > 1000000)
								{
									flag = true;
									break;
								}
								if (Operators.CompareString(arrParts_strPartGate[num13], "O", TextCompare: false) == 0)
								{
									num11++;
									arrWireOutInOrUIDBracket[num10, 0] = num11;
									arrWireOutInOrUIDBracket[num10, num11] = num13;
									arrWireOutInOrInLfdNrBracket[num10, 0] = num11;
									arrWireOutInOrInLfdNrBracket[num10, num11] = arrParts_intPartGateOutInLfdNr[num14];
								}
								if (!((arrWireOutStartIndex[num13] > 0) | (num13 == 0)))
								{
									break;
								}
								num14 = num13;
								num13 = (int)arrWireOut[(int)(arrWireOutStartIndex[num13] + arrWireOut[(int)(arrWireOutStartIndex[num13] + 1)] + 2)];
							}
							while (!((num14 == 0) & (num13 == 0)));
							if (flag)
							{
								arrWireAWL[0] = 0L;
								arrWireAWL[1] = 0L;
								arrWireAWLKorr[0] = 0L;
								arrWireAWLKorr[1] = 0L;
								string text3 = Typ + Conversions.ToString(FBNr) + " Netzwerk " + Conversions.ToString(NWNr) + " nicht generierbar (listAwlLines_LADClassic)";
								if (blnDetailausgabe)
								{
									GUI.AddListboxDetail(text3, Clear: false);
								}
								GUI.AddListBoxStatus(text3, Clear: false);
								InfoZielDatei.WriteLine(text3);
								if (Operators.CompareString(Typ, "FB", TextCompare: false) == 0)
								{
									string value = "-----------------------------------------------------";
									ErrorZielDatei.WriteLine(value);
									value = "Generating STL-Code FB" + Conversions.ToString(FBNr) + " Network " + Conversions.ToString(NWNr) + " not possible (DiagGen #212a)";
									ErrorZielDatei.WriteLine(value);
								}
								goto end_IL_0762;
							}
						}
						num12 = (int)(num12 + arrWireOut[num12 + 1] + 3);
						if (num12 < arrWireOut[0])
						{
							continue;
						}
					}
					else
					{
						num12 = (int)(num12 + arrWireOut[num12 + 1] + 3);
						if (num12 < arrWireOut[0])
						{
							continue;
						}
					}
					do
					{
						IL_09ae:
						text2 = Conversions.ToString(10);
						int[] array3 = new int[101];
						arrAnzAnweisImOderZweige = new long[101];
						int num20 = 0;
						arrKlammerEbenePartconUId[0] = num20;
						int num21 = num;
						int num22 = 0;
						array3[0] = num;
						bool flag2 = true;
						int num23 = 0;
						bool flag3 = false;
						bool flag4 = false;
						bool flag5 = true;
						int num24 = num2 + 1;
						int num25 = 0;
						while (true)
						{
							if ((num23 > arrWireOutEndeOderUID[(int)(num + arrWireOut[num + 2] + 3)]) & (arrWireOutEndeOderUID[(int)(num + arrWireOut[num + 2] + 2)] > 0))
							{
								flag3 = true;
							}
							if ((arrWireOut[num + 2] == 0) | flag5 | flag4 | flag3)
							{
								text2 = Conversions.ToString(20);
								flag5 = false;
								if (arrWireOut[num + 1] > 1)
								{
									text2 = Conversions.ToString(21);
									num21 = num;
									if ((arrWireOut[num + 1] > 2) & (arrWireOut[num + 2] == 0))
									{
										int num26 = (int)arrWireOut[num + 1];
										for (i = 1; i <= num26; i++)
										{
											int num27 = num28;
											int num29 = (int)arrWireOutStartIndex[(int)arrWireOut[num + 2 + i]];
											num27 = (int)arrWireOut[num + 2 + i];
											do
											{
												num28 = (int)arrWireOut[num29 + 3];
												if (Operators.CompareString(arrParts_strPartGate[num28], "O", TextCompare: false) == 0)
												{
													arrWireOutEndeOderUID[num + 2 + i] = num28;
													arrWireOutInLfdNr[num + 2 + i] = arrParts_intPartGateOutInLfdNr[num27];
													arrWireOutInUId[num + 2 + i] = arrParts_intPartGateOutInUID[num27];
													break;
												}
												num29 = (int)arrWireOutStartIndex[num28];
												num27 = num28;
											}
											while (num29 != 0);
										}
									}
									string left;
									if (num != intStartIndex_arrWireOutPowerRail)
									{
										if (arrWireOut[num + 2] == 0L)
										{
											int num30 = (int)arrWireOut[num + 1];
											for (i = 1; i <= num30; i++)
											{
												int num5 = (int)arrWireOutStartIndex[(int)arrWireOut[num + 2 + i]];
												if (num5 == 0)
												{
													continue;
												}
												do
												{
													int num6 = (int)arrWireOut[num5 + 3];
													if (Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num + 2 + i]], "Contact", TextCompare: false) != 0)
													{
														break;
													}
													if (Strings.Len(arrParts_strPartGate[num6]) < 6)
													{
														left = arrParts_strPartGate[num6];
													}
													else
													{
														left = ((Operators.CompareString(Strings.Left(arrParts_strPartGate[num6], 6), "Return", TextCompare: false) != 0) ? arrParts_strPartGate[num6] : Strings.Left(arrParts_strPartGate[num6], 6));
													}
													if ((Operators.CompareString(arrParts_strPartGate[num6], "Coil", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num6], "SCoil", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num6], "RCoil", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num6], "PBox", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num6], "NBox", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num6], "Move", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num6], "JMove", TextCompare: false) == 0) | (Operators.CompareString(left, "Return", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num6], "Jump", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num6], "JumpNot", TextCompare: false) == 0))
													{
														arrWireOutEndeCoilUID[num + 2 + i] = num6;
														break;
													}
													num5 = (int)arrWireOutStartIndex[num6];
												}
												while (num5 != 0);
											}
											int num31 = (int)(arrWireOut[num + 1] - 1);
											for (i = 1; i <= num31; i++)
											{
												if (arrWireOutEndeCoilUID[num + 3] == arrWireOutEndeCoilUID[num + 3 + i])
												{
													continue;
												}
												arrWireOutLADAUX[num] = 1L;
												if (arrWireOutLADAUX[num + 2] == 0L)
												{
													num3++;
													arrWireOutLADAUX[num + 2] = num3;
													if (num3 > 10)
													{
														array = (int[,])Utils.CopyArray(array, new int[1001, 21]);
														array2 = (int[,])Utils.CopyArray(array2, new int[1001, 21]);
													}
												}
												int num32 = 0;
												array2[0, (int)arrWireOutLADAUX[num + 2]] = 0;
												for (int j = num2; j >= 1; j += -1)
												{
													num32++;
													array[0, (int)arrWireOutLADAUX[num + 2]] = num32;
													array[num32, (int)arrWireOutLADAUX[num + 2]] = (int)arrWireAWL[num2 + 1 - num32];
													array2[num32, (int)arrWireOutLADAUX[num + 2]] = j;
													array2[0, (int)arrWireOutLADAUX[num + 2]] = num2;
													if (Strings.Len(arrParts_strPartGate[(int)arrWireAWL[j - 1]]) < 6)
													{
														left = arrParts_strPartGate[(int)arrWireAWL[j - 1]];
													}
													else
													{
														left = ((Operators.CompareString(Strings.Left(arrParts_strPartGate[(int)arrWireAWL[j - 1]], 6), "Return", TextCompare: false) != 0) ? arrParts_strPartGate[(int)arrWireAWL[j - 1]] : Strings.Left(arrParts_strPartGate[(int)arrWireAWL[j - 1]], 6));
													}
													if ((Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[j - 1]], "Coil", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[j - 1]], "SCoil", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[j - 1]], "RCoil", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[j - 1]], "PBox", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[j - 1]], "NBox", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[j - 1]], "Move", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[j - 1]], "JMove", TextCompare: false) == 0) | (Operators.CompareString(left, "Return", TextCompare: false) == 0))
													{
														break;
													}
												}
												_ = 1;
											}
										}
										if (flag4)
										{
											i = i;
										}
										flag4 = false;
										if ((arrWireOutLADAUX[num] == 1) & (arrWireOutLADAUX[num + 1] == 0))
										{
											num2++;
											arrWireAWL[0] = num2;
											arrWireAWL[num2] = intIndex_strPartGate_LADAUXout;
											arrWireAWLKorr[num2] = arrWireAWL[num2];
											arrWireAWLKLammerEbene[num2] = num20;
											arrAnzAnweisImOderZweige[num20]++;
											arrWireOutLADAUX[num + 1] = 1L;
										}
										if (arrWireOutLADAUX[num + 1] == 1)
										{
											if (arrWireOut[num + 2] == 0L)
											{
												arrWireOutLADAUX[(int)(num + 3 + arrWireOut[num + 2])] = arrWireOutEndeCoilUID[(int)(num + 3 + arrWireOut[num + 2])];
												for (int j = array[0, (int)arrWireOutLADAUX[num + 2]]; j >= 1; j += -1)
												{
													num2++;
													arrWireAWL[0] = num2;
													arrWireAWL[num2] = array[j, (int)arrWireOutLADAUX[num + 2]];
													arrWireAWLKorr[num2] = arrWireAWL[num2];
													arrWireAWLKLammerEbene[num2] = num20;
													arrAnzAnweisImOderZweige[num20]++;
													num22 = num;
												}
											}
											else if (arrWireOut[num + 2] < arrWireOut[num + 1])
											{
												if (arrWireOutEndeCoilUID[(int)(num + 2 + arrWireOut[num + 2])] != arrWireOutEndeCoilUID[(int)(num + 3 + arrWireOut[num + 2])])
												{
													for (int j = array[0, (int)arrWireOutLADAUX[num + 2]]; j >= 1; j += -1)
													{
														num2++;
														arrWireAWL[0] = num2;
														arrWireAWL[num2] = array[j, (int)arrWireOutLADAUX[num + 2]];
														arrWireAWLKorr[num2] = arrWireAWL[num2];
														arrWireAWLKLammerEbene[num2] = num20;
														arrAnzAnweisImOderZweige[num20]++;
														num22 = num;
													}
												}
												arrWireOutLADAUX[(int)(num + 3 + arrWireOut[num + 2])] = arrWireOutEndeCoilUID[(int)(num + 3 + arrWireOut[num + 2])];
											}
										}
									}
									if (Strings.Len(arrParts_strPartGate[(int)arrWireOut[num + 3]]) < 6)
									{
										left = arrParts_strPartGate[(int)arrWireOut[num + 3]];
									}
									else
									{
										left = ((Operators.CompareString(Strings.Left(arrParts_strPartGate[(int)arrWireOut[num + 3]], 6), "Return", TextCompare: false) != 0) ? arrParts_strPartGate[(int)arrWireOut[num + 3]] : Strings.Left(arrParts_strPartGate[(int)arrWireOut[num + 3]], 6));
									}
									string left2;
									if (Strings.Len(arrParts_strPartGate[(int)arrWireOut[(int)(num + 3 + arrWireOut[num + 2])]]) < 6)
									{
										left2 = arrParts_strPartGate[(int)arrWireOut[(int)(num + 3 + arrWireOut[num + 2])]];
									}
									else
									{
										left2 = ((Operators.CompareString(Strings.Left(arrParts_strPartGate[(int)arrWireOut[(int)(num + 3 + arrWireOut[num + 2])]], 6), "Return", TextCompare: false) != 0) ? arrParts_strPartGate[(int)arrWireOut[(int)(num + 3 + arrWireOut[num + 2])]] : Strings.Left(arrParts_strPartGate[(int)arrWireOut[(int)(num + 3 + arrWireOut[num + 2])]], 6));
									}
									if ((arrWireOut[num + 2] < arrWireOut[num + 1]) & ((Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num + 3]], "Coil", TextCompare: false) != 0) | (num == 1)) & ((Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num + 3]], "SCoil", TextCompare: false) != 0) | (num == 1)) & ((Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num + 3]], "RCoil", TextCompare: false) != 0) | (num == 1)) & ((Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num + 3]], "PBox", TextCompare: false) != 0) | (num == 1)) & ((Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num + 3]], "NBox", TextCompare: false) != 0) | (num == 1)) & ((Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[num + 3]], "Move", TextCompare: false) != 0) | (num == 1)) & (Operators.CompareString(left, "Return", TextCompare: false) != 0) & (Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[(int)(num + 3 + arrWireOut[num + 2])]], "Coil", TextCompare: false) != 0) & (Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[(int)(num + 3 + arrWireOut[num + 2])]], "SCoil", TextCompare: false) != 0) & (Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[(int)(num + 3 + arrWireOut[num + 2])]], "RCoil", TextCompare: false) != 0) & (Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[(int)(num + 3 + arrWireOut[num + 2])]], "PBox", TextCompare: false) != 0) & (Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[(int)(num + 3 + arrWireOut[num + 2])]], "NBox", TextCompare: false) != 0) & (Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[(int)(num + 3 + arrWireOut[num + 2])]], "Move", TextCompare: false) != 0) & (Operators.CompareString(left2, "Return", TextCompare: false) != 0))
									{
										num10 = 0;
										int num33 = ((num != intStartIndex_arrWireOutPowerRail) ? ((int)arrWireOut[num]) : 0);
										int num34 = (int)arrWireOutInOrUID[0, 1];
										for (i = 1; i <= num34; i++)
										{
											if ((arrWireOutInOrUID[i, 1] == num33) & (arrWireOutInOrUID[i, 2] == arrWireOut[(int)(num + 3 + arrWireOut[num + 2])]))
											{
												num10 = i;
												break;
											}
										}
										if (num10 > 0)
										{
											int num35 = (int)arrWireOutInOrUID[num10, 0];
											for (i = 3; i <= num35; i++)
											{
												int num36 = (int)arrWireOutInOrUID[num10, i];
												int num37 = (int)arrWireOutInOrInLfdNr[num10, i];
												bool flag6 = false;
												int num38 = (int)arrWireOutInOrUID[0, 1];
												for (int j = 1; j <= num38; j++)
												{
													if (arrWireOutInOrUID[j, 1] == num33)
													{
														int num39 = (int)arrWireOutInOrUID[j, 0];
														for (int k = 3; k <= num39; k++)
														{
															if (arrWireOutInOrUIDAwlABrack[j, k] == num36)
															{
																flag6 = true;
																break;
															}
														}
													}
													if (flag6)
													{
														break;
													}
												}
												bool flag7 = false;
												if (!flag6)
												{
													int num40 = num10 + 1;
													int num41 = (int)arrWireOutInOrUID[0, 1];
													for (int j = num40; j <= num41; j++)
													{
														if (arrWireOutInOrUID[num10, 1] == arrWireOutInOrUID[j, 1])
														{
															int num42 = (int)arrWireOutInOrUID[j, 0];
															for (int k = 3; k <= num42; k++)
															{
																if ((arrWireOutInOrUID[j, k] == num36) & (arrWireOutInOrInLfdNr[j, k] > num37))
																{
																	arrWireOutInOrUIDAwlABrack[num10, i] = arrWireOutInOrUID[num10, i];
																	arrWireOutInOrInLfdNrAwlABrack[num10, i] = arrWireOutInOrInLfdNr[num10, i];
																	flag7 = true;
																	break;
																}
															}
														}
														if (flag7)
														{
															break;
														}
													}
												}
												if (!flag7)
												{
													continue;
												}
												int num43 = (int)arrWireOutInOrUID[num10, 1];
												int num44 = (int)arrWireOutInOrUIDAwlABrack[num10, i];
												int num45 = (int)arrWireOutInOrInLfdNrAwlABrack[num10, i];
												bool flag8 = false;
												int num46 = 0;
												int num47 = 0;
												int num48 = 0;
												int num49 = (int)arrWireOutInOrUID[0, 1];
												for (int j = 1; j <= num49; j++)
												{
													if (arrWireOutInOrUID[j, 1] == num43)
													{
														flag8 = true;
														int num50 = (int)arrWireOutInOrUID[j, 0];
														for (int k = 3; k <= num50; k++)
														{
															if ((arrWireOutInOrUIDBracket[j, k] == num44) & (num45 < arrWireOutInOrInLfdNrBracket[j, k]) & ((num45 < num48) | (num48 == 0)))
															{
																num48 = (int)arrWireOutInOrInLfdNrBracket[j, k];
																arrWireOutInOrUIDAwlABrackBracket[j, k] = arrWireOutInOrUIDBracket[j, k];
																arrWireOutInOrLfdNrAwlABrackBracket[j, k] = arrWireOutInOrInLfdNrBracket[j, k];
																if ((num46 > 0) & (num47 > 0))
																{
																	arrWireOutInOrUIDAwlABrackBracket[num46, num47] = 0L;
																	arrWireOutInOrLfdNrAwlABrackBracket[num46, num47] = 0L;
																}
																num46 = j;
																num47 = k;
															}
														}
													}
													else if (flag8)
													{
														break;
													}
												}
												num20++;
												arrKlammerEbenePartconUId[0] = num20;
												arrKlammerEbenePartconUId[num20] = num;
												arrKlammerEbeneAnzOderZweige[num20] = arrWireOut[num + 1];
												array3[num20] = num;
												num2++;
												arrWireAWL[0] = num2;
												arrWireAWL[num2] = intIndex_strPartGate_UndKlammerAuf;
												arrWireAWLKorr[num2] = arrWireAWL[num2];
												arrWireAWLKLammerEbene[num2] = num20;
												arrWireOutInOrUIDZaehlerAwlABrack[num36]++;
											}
										}
									}
									if (num20 > 8)
									{
										string text3 = Typ + Conversions.ToString(FBNr) + " Netzwerk " + Conversions.ToString(NWNr) + "  maximale Anzahl von 8 Klammernebenen überschritten";
										strFehlerTextKOPnichtUebersetzbar = "TIA-Quelle hat mehr als 8 Klammernebenen";
										if (blnDetailausgabe)
										{
											GUI.AddListboxDetail(text3, Clear: false);
										}
										GUI.AddListBoxStatus(text3, Clear: false);
										InfoZielDatei.WriteLine(text3);
									}
								}
								flag3 = false;
							}
							text2 = Conversions.ToString(30);
							text2 = Conversions.ToString(40);
							arrWireOut[num + 2] = arrWireOut[num + 2] + 1;
							int num51 = num52;
							if (arrWireOut[num + 2] > arrWireOut[num + 1])
							{
								num = 0;
								text2 = Conversions.ToString(110);
								if (num22 > 0)
								{
									num = num22;
									flag4 = true;
								}
								else
								{
									num = num21;
								}
							}
							else
							{
								num52 = (int)arrWireOut[(int)(num + arrWireOut[num + 2] + 2)];
								text2 = Conversions.ToString(50);
								num2++;
								arrWireAWL[0] = num2;
								arrWireAWL[num2] = num52;
								arrWireAWLKorr[num2] = arrWireAWL[num2];
								arrWireAWLKLammerEbene[num2] = num20;
								arrAnzAnweisImOderZweige[num20]++;
								if (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[num2]], "Contact", TextCompare: false) == 0)
								{
									num25++;
								}
								if (flag2)
								{
									flag2 = false;
								}
								text2 = Conversions.ToString(60);
								switch (arrParts_strPartGate[num52])
								{
								case "O":
								{
									text2 = Conversions.ToString(70);
									arrParts_intCounterOder[num52]++;
									if (Operators.CompareString(text, "1", TextCompare: false) == 0)
									{
										arrParts_intOderIndex1Klammerebene[num52] = num20;
									}
									if (arrAnzAnweisImOderZweige[num20] == 2)
									{
										if (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[num2 - 1]], "BRACKET", TextCompare: false) == 0)
										{
											arrParts_strPartGate[(int)arrWireAWL[num2 - 2]] = "OContact";
										}
										else if ((num23 == num52) | (num23 == 0))
										{
											arrParts_strPartGate[(int)arrWireAWL[num2 - 1]] = "OContact";
										}
										if (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[num2 - 2]], "A_BRACK", TextCompare: false) == 0)
										{
											arrParts_strPartGate[(int)arrWireAWL[num2 - 1]] = "OContact";
										}
									}
									arrAnzAnweisImOderZweige[num20] = 0L;
									int num67 = 0;
									int num44 = num52;
									int num45 = ((Operators.CompareString(arrWires_strPartConPinName_InNr[num51], null, TextCompare: false) != 0) ? (((Operators.CompareString(Strings.Left(arrWires_strPartConPinName_InNr[num51], 2), "in", TextCompare: false) == 0) & (Strings.Len(arrWires_strPartConPinName_InNr[num51]) > 2)) ? Conversions.ToInteger(Strings.Mid(arrWires_strPartConPinName_InNr[num51], 3, Strings.Len(arrWires_strPartConPinName_InNr[num51]) - 2)) : 0) : 0);
									int num68 = (int)arrWireOutInOrUID[0, 1];
									for (int j = 1; j <= num68; j++)
									{
										int num69 = (int)arrWireOutInOrUID[j, 0];
										for (int k = 3; k <= num69; k++)
										{
											if ((arrWireOutInOrUIDAwlABrackBracket[j, k] == num44) & (arrWireOutInOrLfdNrAwlABrackBracket[j, k] == num45))
											{
												num67++;
											}
										}
									}
									string left3 = text;
									if (Operators.CompareString(text, Conversions.ToString(arrParts_intPartTemplateValueIntValue[num52]), TextCompare: false) == 0)
									{
										arrWireAWL[num2] = intIndex_strPartGate_KlammerZu;
										arrWireAWLKorr[num2] = arrWireAWL[num2];
										arrWireAWLKLammerEbene[num2] = num20;
										num = (int)arrWireOutStartIndex[num52];
										if (num20 >= 1)
										{
											num20--;
										}
										int num70 = num67 - 1;
										for (i = 1; i <= num70; i++)
										{
											num2++;
											arrWireAWL[0] = num2;
											arrWireAWL[num2] = intIndex_strPartGate_KlammerZu;
											arrWireAWLKorr[num2] = arrWireAWL[num2];
											arrWireAWLKLammerEbene[num2] = num20;
											if (num20 >= 1)
											{
												num20--;
											}
											arrWireOutInOrUIDZaehlerAwlABrack[num52]--;
										}
										if (arrWireOutInOrUIDZaehlerAwlABrack[num52] >= 1)
										{
											int num71 = (int)(arrWireOutInOrUIDZaehlerAwlABrack[num52] - 1);
											for (i = 1; i <= num71; i++)
											{
												num2++;
												arrWireAWL[0] = num2;
												arrWireAWL[num2] = intIndex_strPartGate_KlammerZu;
												arrWireAWLKorr[num2] = arrWireAWL[num2];
												arrWireAWLKLammerEbene[num2] = num20;
												if (num20 >= 1)
												{
													num20--;
												}
												arrWireOutInOrUIDZaehlerAwlABrack[num52]--;
											}
										}
										arrKlammerEbenePartconUId[0] = num20;
									}
									else
									{
										text2 = Conversions.ToString(80);
										int num54 = (int)arrKlammerEbenePartconUId[num20];
										int num55 = (int)arrWireOut[num54 + 1];
										if ((int)arrWireOut[num54 + 2] >= num55)
										{
											int num72 = num67;
											for (i = 1; i <= num72; i++)
											{
												num2++;
												arrWireAWL[0] = num2;
												arrWireAWL[num2] = arrWireAWL[num2 - 1];
												arrWireAWL[num2 - 1] = intIndex_strPartGate_KlammerZu;
												arrWireAWLKorr[num2 - 1] = arrWireAWL[num2 - 1];
												arrWireAWLKorr[num2] = arrWireAWL[num2];
												arrWireAWLKLammerEbene[num2 - 1] = num20;
												arrWireAWLKLammerEbene[num2] = num20;
												arrWireOutInOrUIDZaehlerAwlABrack[num52]--;
												if (num20 >= 1)
												{
													num20--;
												}
											}
											arrKlammerEbenePartconUId[0] = num20;
											num = array3[num20];
										}
										else
										{
											num = (int)arrKlammerEbenePartconUId[num20];
											arrAnzAnweisImOderZweige[num20] = 0L;
										}
									}
									num23 = num52;
									break;
								}
								case "Coil":
								case "SCoil":
								case "RCoil":
								case "PBox":
								case "NBox":
								{
									text2 = Conversions.ToString(90);
									bool flag9;
									if (num == intStartIndex_arrWireOutPowerRail)
									{
										num2++;
										arrWireAWL[0] = num2;
										arrWireAWL[num2] = arrWireAWL[num2 - 1];
										arrWireAWLKorr[num2] = arrWireAWL[num2];
										arrWireAWL[num2 - 1] = intIndex_strPartGate_1Contact;
										arrWireAWLKorr[num2 - 1] = arrWireAWL[num2 - 1];
										arrWireAWLKLammerEbene[num2] = num20;
										arrAnzAnweisImOderZweige[num20]++;
										flag9 = true;
									}
									else
									{
										flag9 = false;
									}
									if (arrWireAWL[num2 - 1] == intIndex_strPartGate_LADAUXin)
									{
										num2++;
										arrWireAWL[0] = num2;
										arrWireAWL[num2] = arrWireAWL[num2 - 1];
										arrWireAWLKorr[num2] = arrWireAWL[num2];
										arrWireAWL[num2 - 1] = intIndex_strPartGate_1Contact;
										arrWireAWLKorr[num2 - 1] = arrWireAWL[num2 - 1];
										arrWireAWLKLammerEbene[num2] = num20;
										arrAnzAnweisImOderZweige[num20]++;
									}
									int num56 = num2;
									int num53 = num;
									int num54 = (int)arrWireOut[(int)(num53 + 3 + arrWireOut[num53 + 2])];
									string left3 = arrParts_strPartGate[num54];
									num = (int)arrWireOutStartIndex[num52];
									if ((arrWireOut[num53 + 1] > 1) & !flag9 & ((num != 0) | (Operators.CompareString(left3, "Coil", TextCompare: false) == 0) | (Operators.CompareString(left3, "SCoil", TextCompare: false) == 0) | (Operators.CompareString(left3, "RCoil", TextCompare: false) == 0) | (Operators.CompareString(left3, "PBox", TextCompare: false) == 0) | (Operators.CompareString(left3, "NBox", TextCompare: false) == 0) | (Operators.CompareString(left3, "Move", TextCompare: false) == 0)))
									{
										long num57 = arrWireOut[num53 + 1] - 2;
										for (long num58 = 0L; num58 <= num57; num58++)
										{
											if (Operators.CompareString(arrParts_strPartGate[(int)arrWireOut[(int)(num53 + 4 + num58)]], "Contact", TextCompare: false) == 0)
											{
												arrWireOut[num53 + 2] = arrWireOut[num53 + 2] - 1;
												break;
											}
											num = (int)arrWireOutStartIndex[(int)arrWireOut[(int)(num53 + 4 + num58)]];
											arrWireOut[num53 + 2] = arrWireOut[num53 + 2] + 1;
											if (arrWireAWL[num2] != arrWireOut[(int)(num53 + 4 + num58)])
											{
												num2++;
												arrWireAWL[num2] = arrWireOut[(int)(num53 + 4 + num58)];
												arrWireAWLKorr[num2] = arrWireAWL[num2];
												arrWireAWLKLammerEbene[num2] = num20;
												if (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[num2]], "Move", TextCompare: false) == 0 && num25 > 0)
												{
													arrParts_strPartGate[(int)arrWireAWL[num2]] = "JMove";
												}
												if (num > 0)
												{
													break;
												}
											}
										}
									}
									if (num24 > 0)
									{
										int num59 = num24 + 1;
										int num60 = num24 + 1;
										int num61 = num2 - 1;
										for (i = num60; i <= num61; i++)
										{
											if ((Operators.CompareString(arrParts_strPartGate[(int)arrWireAWLKorr[num59 - 1]], "O", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWLKorr[num59]], "OContact", TextCompare: false) == 0))
											{
												arrWireAWLKorr[num59 - 1] = intIndex_strPartGate_DeleteAwlLine;
											}
											num59++;
										}
									}
									int num62 = 0;
									int num63 = num2;
									for (i = num24; i <= num63; i++)
									{
										if (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWLKorr[i]], "A_BRACK", TextCompare: false) == 0)
										{
											num62++;
										}
									}
									bool flag10 = false;
									if (num62 > 1)
									{
										int num64 = num2 - 1;
										for (i = num24; i <= num64; i++)
										{
											if (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWLKorr[i]], "O", TextCompare: false) == 0)
											{
												flag10 = true;
												break;
											}
										}
										flag10 = false;
									}
									else
									{
										int num65 = num2 - 1;
										for (i = num24; i <= num65; i++)
										{
											if (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[i]], "O", TextCompare: false) == 0)
											{
												flag10 = true;
												break;
											}
										}
									}
									int num66 = num2 - 1;
									for (i = num24; i <= num66; i++)
									{
										if (arrWireAWLKLammerEbene[i] != 1)
										{
											flag10 = false;
											break;
										}
									}
									if (flag10 & (arrWireAWL[num24] == intIndex_strPartGate_UndKlammerAuf) & (arrWireAWL[num56 - 1] == intIndex_strPartGate_KlammerZu))
									{
										arrWireAWLKorr[num24] = intIndex_strPartGate_DeleteAwlLine;
										arrWireAWLKorr[num56 - 1] = intIndex_strPartGate_DeleteAwlLine;
									}
									break;
								}
								case "ReturnValue":
									text2 = Conversions.ToString(91);
									num = (int)arrWireOutStartIndex[num52];
									if (arrAnzAnweisImOderZweige[num20] >= 2)
									{
										arrParts_strPartGate[(int)arrWireAWL[num2]] = "CReturnValue";
									}
									break;
								case "Return":
								case "ReturnTrue":
								case "ReturnFale":
									text2 = Conversions.ToString(92);
									num = (int)arrWireOutStartIndex[num52];
									if (arrAnzAnweisImOderZweige[num20] >= 2)
									{
										arrParts_strPartGate[(int)arrWireAWL[num2]] = "CReturn";
									}
									break;
								case "Move":
								{
									if ((num != intStartIndex_arrWireOutPowerRail) | (num25 > 0))
									{
										arrParts_strPartGate[(int)arrWireAWL[num2]] = "JMove";
									}
									if (arrWireAWL[num2 - 1] == intIndex_strPartGate_LADAUXin)
									{
										num2++;
										arrWireAWL[0] = num2;
										arrWireAWL[num2] = arrWireAWL[num2 - 1];
										arrWireAWLKorr[num2] = arrWireAWL[num2];
										arrWireAWL[num2 - 1] = intIndex_strPartGate_1Contact;
										arrWireAWLKorr[num2 - 1] = arrWireAWL[num2 - 1];
										arrWireAWLKLammerEbene[num2] = num20;
										arrAnzAnweisImOderZweige[num20]++;
									}
									if (num22 > 0)
									{
										flag4 = true;
									}
									int num53 = num;
									if (arrWireOut[num53 + 2] == arrWireOut[num53 + 1])
									{
										int num54 = (int)arrWireOut[(int)(num53 + 3 + arrWireOut[num53 + 2])];
										string left3 = arrParts_strPartGate[num54];
										if (Operators.CompareString(left3, "Contact", TextCompare: false) == 0)
										{
											int num55 = (int)arrWireOutStartIndex[num52];
										}
									}
									break;
								}
								case "Jump":
								case "JumpNot":
									text2 = Conversions.ToString(99);
									num = (int)arrWireOutStartIndex[num52];
									break;
								default:
									text2 = Conversions.ToString(100);
									num = (int)arrWireOutStartIndex[num52];
									break;
								}
								text2 = Conversions.ToString(79);
								if (Operators.CompareString(Strings.Left(arrWires_strPartConPinName_InNr[num52], 2), "in", TextCompare: false) == 0)
								{
									text = Strings.Mid(arrWires_strPartConPinName_InNr[num52], 3, Strings.Len(arrWires_strPartConPinName_InNr[num52]) - 2);
								}
							}
							if (num > 0 && arrWireOut[num + 2] > arrWireOut[num + 1])
							{
								break;
							}
							text2 = Conversions.ToString(120);
							if ((num52 == 0) & (num == 0))
							{
								arrWireAWL[num2] = intPartConUIdStart;
								arrWireAWLKorr[num2] = arrWireAWL[num2];
								num = (int)arrWireOutStartIndex[(int)arrWireAWL[num2]];
							}
							if (num == 0)
							{
								if (num22 > 0)
								{
									num = num22;
									flag4 = true;
								}
								else
								{
									num = (int)intStartIndex_arrWireOutPowerRail;
								}
							}
							if (((num == intStartIndex_arrWireOutPowerRail) & (arrWireOut[num + 2] < arrWireOut[num + 1])) && arrWireOutEndeCoilUID[(int)(num + 2 + arrWireOut[num + 2])] != arrWireOutEndeCoilUID[(int)(num + 3 + arrWireOut[num + 2])])
							{
								goto IL_09ae;
							}
							text2 = Conversions.ToString(130);
						}
						num = (int)intStartIndex_arrWireOutPowerRail;
					}
					while (arrWireOut[num + 2] < arrWireOut[num + 1]);
					for (int num59 = 2; arrWireAWL[num59] != 0L; num59++)
					{
						if ((Operators.CompareString(arrParts_strPartGate[(int)arrWireAWLKorr[num59 - 1]], "O", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWLKorr[num59]], "OContact", TextCompare: false) == 0))
						{
							arrWireAWLKorr[num59 - 1] = intIndex_strPartGate_DeleteAwlLine;
						}
					}
					i = 1;
					do
					{
						if ((array[0, i] > 0) & (arrWireAWLKorr[array2[0, i] + 1] == intIndex_strPartGate_LADAUXout))
						{
							int num73 = array[0, i];
							int j;
							for (j = 1; j <= num73; j++)
							{
								arrWireAWLKorr[array2[j, i]] = intIndex_strPartGate_DeleteAwlLine;
							}
							arrWireAWLKorr[array2[1, i] + 1] = intIndex_strPartGate_DeleteAwlLine;
							if ((array[0, i] == 1) & ((Operators.CompareString(arrParts_strAccessSearchSymbolName[(int)arrWires_intPartConUID_Operand[(int)arrWireAWL[array2[j - 1, i]]]], "Sequence.LAD_AUX", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strAccessSearchSymbolName[(int)arrWires_intPartConUID_Operand[(int)arrWireAWL[array2[j - 1, i]]]], "message.LAD_AUX", TextCompare: false) == 0)))
							{
								int num74 = array2[j - 1, i];
								int num75 = (int)arrWireAWL[0];
								for (int k = num74; k <= num75; k++)
								{
									if ((arrWireAWLKorr[k] == arrWireAWL[array2[j - 1, i]]) & ((Operators.CompareString(arrParts_strPartGate[(int)arrWireAWLKorr[k + 1]], "Contact", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWLKorr[k + 1]], "OContact", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWLKorr[k + 1]], "A_BRACK", TextCompare: false) == 0)))
									{
										arrWireAWLKorr[k] = intIndex_strPartGate_DeleteAwlLine;
									}
								}
							}
						}
						i++;
					}
					while (i <= 10);
					int num76 = (int)arrWireAWL[0];
					for (i = 1; i <= num76; i++)
					{
						if ((Operators.CompareString(arrParts_strAccessSearchSymbolName[(int)arrWires_intPartConUID_Operand[(int)arrWireAWLKorr[i]]], "Sequence.LAD_AUX", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strAccessSearchSymbolName[(int)arrWires_intPartConUID_Operand[(int)arrWireAWLKorr[i]]], "message.LAD_AUX", TextCompare: false) == 0))
						{
							arrWireAWLKorr[i] = intIndex_strPartGate_1Contact;
						}
					}
					goto IL_2cdc;
					continue;
					end_IL_0762:
					break;
				}
				goto end_IL_0018;
				IL_2cdc:
				result = Conversions.ToString(Value: true);
				goto IL_2f30;
				end_IL_0018:;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text3 = "Error: 212," + text2 + "," + Conversions.ToString(intFBNr) + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text3, Clear: false);
				}
				GUI.AddListBoxStatus(text3, Clear: false);
				InfoZielDatei.WriteLine(text3);
				strFehlerTextKOPnichtUebersetzbar = "Error 212";
				string value = "-----------------------------------------------------";
				InfoZielDatei.WriteLine(value);
				value = "Abort: generating STL-Code " + Typ + " " + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible (DiagGen #212)";
				InfoZielDatei.WriteLine(value);
				if (Operators.CompareString(Typ, "FB", TextCompare: false) == 0)
				{
					value = "-----------------------------------------------------";
					ErrorZielDatei.WriteLine(value);
					value = "Abort: generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible (DiagGen #212)";
					ErrorZielDatei.WriteLine(value);
				}
				result = Conversions.ToString(Value: false);
				ProjectData.ClearProjectError();
				goto IL_2f30;
			}
			result = Conversions.ToString(Value: true);
			goto IL_2f30;
		}
		IL_2f30:
		return result;
	}

	private string AwlCode_LADCLASSIC(ref StreamWriter AwlZielDatei, ref StreamWriter InfoZielDatei, ref StreamWriter ErrorZielDatei, string[] arrstr_DBZugriffeFBAbsolut, string[] arrstr_DBZugriffeFBSymb, string[] arrstr_DBZugriffeFBSymbDBName, string[] arrstr_DBZugriffeFBSymbVariableName, ref int intZeigerDBZugriffeFB, ref string[] arrstr_QV, string strFBNrNWNr, ref string strMessageNo, ref string[,] arrstrStepNr_Comment, string strNWTitle, string strNWComment, ref string strNWLabel, ref string[] arrstr_KeyWords, ref string[,] arrstrFB, ref string[,] arrstrFBInfo, ref string[,] arrstrFBInfoZ, ref long[,] arrlngFBInfo, ref long[,] arrlngFBInfoZ, ref string[,] arrstrSKInfo, ref string[,] arrstrSKInfoZ, ref long[,] arrlngSKInfo, ref long[,] arrlngSKInfoZ, int FBNr, int NWNr, string Typ, ref string[,] arrstrSKVerweigung)
	{
		string text = null;
		string text2 = null;
		string result;
		checked
		{
			string text16;
			try
			{
				text2 = Conversions.ToString(0);
				bool flag = false;
				string text3 = " ";
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text3, Clear: false);
				}
				InfoZielDatei.WriteLine(text3);
				int num = 0;
				intPartConOut_ListeIn_LesezeigerAWL = 1L;
				intZeigerAWLNextLine = 1L;
				int num2 = (int)arrWireAWLKorr[(int)intZeigerAWLNextLine];
				int num3 = default;
				strPartConPinName_InNr = arrWires_strPartConPinName_InNr[num3];
				strPartConPinName_InNr = "";
				strNWLabel = "";
				string text5 = default;
				if (Operators.CompareString(strFehlerTextKOPnichtUebersetzbar, "", TextCompare: false) != 0)
				{
					string text4 = ((Operators.CompareString(arrLabels_strLabelName[0], "", TextCompare: false) == 0) ? "      " : (arrLabels_strLabelName[0] + ": "));
					text5 = "NOP   0";
					string text6 = "";
					string text7 = "";
					text = "; ";
					string text8 = "1";
					string text9 = text4 + text5 + text6 + text + "   //" + strFehlerTextKOPnichtUebersetzbar;
					AwlZielDatei.WriteLine(text9);
					WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text9, ref arrstrSKVerweigung);
					text3 = " Zeile " + text8 + " " + text9 + "   " + text7;
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text3, Clear: false);
					}
					InfoZielDatei.WriteLine(text3);
					result = Conversions.ToString(Value: true);
					goto IL_3538;
				}
				if (blnAbbruchNWzuGross)
				{
					string text4 = ((Operators.CompareString(arrLabels_strLabelName[0], "", TextCompare: false) == 0) ? "      " : (arrLabels_strLabelName[0] + ": "));
					text5 = "NOP   1";
					string text6 = "";
					string text7 = "";
					text = "; ";
					string text8 = "1";
					string text9 = text4 + text5 + text6 + text + "   //too many operands";
					AwlZielDatei.WriteLine(text9);
					result = Conversions.ToString(Value: true);
					goto IL_3538;
				}
				text2 = Conversions.ToString(10);
				do
				{
					num++;
					string text8 = Conversions.ToString(num);
					string text4;
					if ((num == 1) | flag)
					{
						if (Operators.CompareString(arrLabels_strLabelName[0], "", TextCompare: false) != 0)
						{
							strNWLabel = arrLabels_strLabelName[0];
							text4 = arrLabels_strLabelName[0] + ": ";
							flag = true;
							int num4 = 0;
							do
							{
								if (Operators.CompareString(arrstrStepNr_Comment[num4, 1], arrLabels_strLabelName[0], TextCompare: false) == 0)
								{
									arrstrStepNr_Comment[num4, 2] = strNWTitle;
									arrstrStepNr_Comment[num4, 3] = strNWComment;
									break;
								}
								num4++;
							}
							while (num4 <= 255);
						}
						else
						{
							text4 = "      ";
						}
					}
					else
					{
						text4 = "      ";
					}
					bool flag2 = false;
					bool flag3 = false;
					bool flag4 = false;
					bool flag5 = false;
					bool flag6 = false;
					string text10 = "";
					switch (arrParts_strPartGate[num2])
					{
					case "Contact":
						switch (arrParts_strPartGateOriginal[num2])
						{
						case "Contact":
							if (Operators.CompareString(arrParts_strPartNegated_PinName[num2], "operand", TextCompare: false) != 0)
							{
								text5 = ((!GUI.bMneInt) ? "U" : "A");
							}
							else
							{
								text5 = ((!GUI.bMneInt) ? "UN" : "AN");
							}
							text = "; ";
							break;
						case "Gt":
						case "Ge":
						case "Lt":
						case "Le":
						case "Eq":
						case "Ne":
							WriteAWLVergleicher(ref AwlZielDatei, ref InfoZielDatei, ref ErrorZielDatei, num2, arrstr_DBZugriffeFBAbsolut, arrstr_DBZugriffeFBSymb, arrstr_DBZugriffeFBSymbDBName, arrstr_DBZugriffeFBSymbVariableName, ref intZeigerDBZugriffeFB, arrParts_strPartGateOriginal[num2], "R", "A", ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, ref arrstrSKVerweigung);
							num = (int)intLADZeile;
							text5 = "";
							text = "";
							break;
						}
						break;
					case "OContact":
						switch (arrParts_strPartGateOriginal[num2])
						{
						case "Contact":
							if (Operators.CompareString(arrParts_strPartNegated_PinName[num2], "operand", TextCompare: false) != 0)
							{
								text5 = ((!GUI.bMneInt) ? "O" : "O");
							}
							else
							{
								text5 = ((!GUI.bMneInt) ? "ON" : "ON");
							}
							text = "; ";
							break;
						case "Gt":
						case "Ge":
						case "Lt":
						case "Le":
						case "Eq":
						case "Ne":
							WriteAWLVergleicher(ref AwlZielDatei, ref InfoZielDatei, ref ErrorZielDatei, num2, arrstr_DBZugriffeFBAbsolut, arrstr_DBZugriffeFBSymb, arrstr_DBZugriffeFBSymbDBName, arrstr_DBZugriffeFBSymbVariableName, ref intZeigerDBZugriffeFB, arrParts_strPartGateOriginal[num2], "R", "A", ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, ref arrstrSKVerweigung);
							num = (int)intLADZeile;
							text5 = "";
							text = "";
							break;
						}
						break;
					case "1Contact":
						text5 = ((!GUI.bMneInt) ? "U" : "A");
						break;
					case "Coil":
						text5 = "=";
						text = "; ";
						flag5 = Operators.CompareString(arrParts_strPartNegated_PinName[num2], "operand", TextCompare: false) == 0;
						flag6 = Operators.CompareString(arrParts_strPartGateKonnektor[num2], "Konnektor", TextCompare: false) == 0;
						blnSWCheck_PulseOMSync = false;
						break;
					case "SCoil":
						text5 = "S";
						text = "; ";
						flag5 = Operators.CompareString(arrParts_strPartNegated_PinName[num2], "operand", TextCompare: false) == 0;
						flag6 = Operators.CompareString(arrParts_strPartGateKonnektor[num2], "Konnektor", TextCompare: false) == 0;
						blnSWCheck_PulseOMSync = false;
						break;
					case "RCoil":
						text5 = "R";
						text = "; ";
						flag5 = Operators.CompareString(arrParts_strPartNegated_PinName[num2], "operand", TextCompare: false) == 0;
						flag6 = Operators.CompareString(arrParts_strPartGateKonnektor[num2], "Konnektor", TextCompare: false) == 0;
						blnSWCheck_PulseOMSync = false;
						break;
					case "PBox":
						text5 = "FP";
						text = "; ";
						flag5 = Operators.CompareString(arrParts_strPartNegated_PinName[num2], "operand", TextCompare: false) == 0;
						flag6 = Operators.CompareString(arrParts_strPartGateKonnektor[num2], "Konnektor", TextCompare: false) == 0;
						blnSWCheck_PulseOMSync = false;
						break;
					case "NBox":
						text5 = "FN";
						text = "; ";
						flag5 = Operators.CompareString(arrParts_strPartNegated_PinName[num2], "operand", TextCompare: false) == 0;
						flag6 = Operators.CompareString(arrParts_strPartGateKonnektor[num2], "Konnektor", TextCompare: false) == 0;
						blnSWCheck_PulseOMSync = false;
						break;
					case "O":
						if (Operators.CompareString(strPartConPinName_InNr, "in" + Conversions.ToString(arrParts_intPartTemplateValueIntValue[num2]), TextCompare: false) == 0)
						{
							text5 = ")";
							text = "; ";
						}
						else
						{
							text5 = "O";
							text = "; ";
						}
						break;
					case "Return":
					case "ReturnTrue":
					case "ReturnFalse":
						text5 = ((!GUI.bMneInt) ? "BEA" : "BEU");
						text = "; ";
						blnSWCheck_PulseOMSync = false;
						break;
					case "UReturn":
						text5 = ((!GUI.bMneInt) ? "BEA" : "BEU");
						text = "; ";
						blnSWCheck_PulseOMSync = false;
						break;
					case "CReturn":
						text5 = ((!GUI.bMneInt) ? "BEB" : "BEC");
						text = "; ";
						blnSWCheck_PulseOMSync = false;
						break;
					case "ReturnValue":
						text5 = ((!GUI.bMneInt) ? "BEA" : "BEU");
						text = "; ";
						blnSWCheck_PulseOMSync = false;
						break;
					case "UReturnValue":
						text5 = ((!GUI.bMneInt) ? "BEA" : "BEU");
						text = "; ";
						blnSWCheck_PulseOMSync = false;
						break;
					case "CReturnValue":
						text5 = ((!GUI.bMneInt) ? "BEB" : "BEC");
						text = "; ";
						blnSWCheck_PulseOMSync = false;
						break;
					case "Move":
					case "JMove":
					{
						int num5;
						string strSprungmarkeNW;
						if (Operators.CompareString(arrParts_strPartGate[num2], "Move", TextCompare: false) == 0)
						{
							num5 = 0;
							strSprungmarkeNW = text4;
							text4 = "      ";
							flag = false;
						}
						else
						{
							num5 = -1;
							strSprungmarkeNW = text4;
						}
						blnSWCheck_PulseOMSync_AnfMeld = false;
						intLADZeile = num;
						WriteAWLMoveBefehl(AwlZielDatei, ref InfoZielDatei, ref ErrorZielDatei, num2, num5 != 0, arrstr_DBZugriffeFBAbsolut, arrstr_DBZugriffeFBSymb, arrstr_DBZugriffeFBSymbDBName, arrstr_DBZugriffeFBSymbVariableName, ref intZeigerDBZugriffeFB, strSprungmarkeNW, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, ref arrstrSKVerweigung);
						num = (int)intLADZeile;
						text5 = "";
						text = "";
						if (blnSWCheck_PulseOMSync_AnfMeld)
						{
							blnSWCheck_PulseOMSync_AnfMeld = false;
							if ((Operators.CompareString(Typ, "FB", TextCompare: false) == 0) & !blnLastNetwork)
							{
								string value = "-----------------------------------------------------";
								ErrorZielDatei.WriteLine(value);
								value = "FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + ": note branching #Sequence.stepNplus1 programing #sequence.pos_Pulse_OM_Sync missing (needed for synchronizing)";
								ErrorZielDatei.WriteLine(value);
							}
						}
						break;
					}
					case "Jump":
						text5 = ((!GUI.bMneInt) ? "SPB" : "JC");
						flag4 = true;
						text10 = arrParts_strAccessLabelName[(int)arrWires_intPartConUID_Operand[num2]];
						text = "; ";
						blnSWCheck_PulseOMSync = false;
						break;
					case "JumpNot":
						text5 = ((!GUI.bMneInt) ? "SPBN" : "JCN");
						flag4 = true;
						text10 = arrParts_strAccessLabelName[(int)arrWires_intPartConUID_Operand[num2]];
						text = "; ";
						blnSWCheck_PulseOMSync = false;
						break;
					case "JmpList":
						intLADZeile = num;
						WriteAWLJmpList(ref AwlZielDatei, ref InfoZielDatei, ref ErrorZielDatei, num2, ref arrstrStepNr_Comment, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, ref arrstrSKVerweigung);
						num = (int)intLADZeile;
						text5 = "";
						text = "";
						blnSWCheck_PulseOMSync = false;
						break;
					case "A_BRACK":
						text5 = ((!GUI.bMneInt) ? "U(" : "A(");
						text = "; ";
						break;
					case "BRACKET":
						text5 = ")";
						text = "; ";
						break;
					case "LADAUX_out":
						text5 = "=";
						text = "; ";
						flag2 = true;
						break;
					case "LADAUX_in":
						text5 = ((!GUI.bMneInt) ? "U" : "A");
						text = "; ";
						flag2 = true;
						break;
					case "DeleteAwlLine":
						text5 = "";
						text = "";
						flag3 = true;
						break;
					case "Not":
						text5 = "NOT";
						text = "; ";
						break;
					default:
						text5 = "";
						Operators.CompareString(arrParts_strPartGate[num2], "", TextCompare: false);
						break;
					}
					text2 = Conversions.ToString(300);
					int num6 = Strings.Len(text5);
					if (Operators.CompareString(text5, "", TextCompare: false) != 0)
					{
						for (int i = num6; i <= 5; i++)
						{
							text5 += " ";
						}
					}
					string text7 = " ";
					string text6 = "";
					text2 = Conversions.ToString(310);
					if (arrWires_intPartConUID_Operand[num2] > 0)
					{
						bool flag7 = false;
						switch (arrParts_strAccessScope[(int)arrWires_intPartConUID_Operand[num2]])
						{
						case "LocalVariable":
						{
							text7 = "#" + arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_Operand[num2]];
							text6 = text7;
							int num7 = Information.UBound(arrstrFBStaticName);
							for (int j = 1; j <= num7; j++)
							{
								if (Operators.CompareString(arrstrFBStaticName[j], arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_Operand[num2]], TextCompare: false) == 0)
								{
									string text11 = ((Strings.Len(arrstrFBStaticAddressAbsolutByteNr[j]) >= 5) ? arrstrFBStaticAddressAbsolutByteNr[j] : (Strings.Left("                                                                                ", 5 - Strings.Len(arrstrFBStaticAddressAbsolutByteNr[j])) + arrstrFBStaticAddressAbsolutByteNr[j]));
									_ = arrstrFBStaticAddressAbsolutByteNr[j];
									switch (arrstrFBStaticDataType[j])
									{
									case "Bool":
										text6 = arrstrFBStaticAddressAbsolutDBNr + ".DBX" + text11 + "." + arrstrFBStaticAddressAbsolutBitNr[j];
										flag7 = true;
										break;
									case "Byte":
									case "Char":
									case "SInt":
									case "USInt":
										text6 = arrstrFBStaticAddressAbsolutDBNr + ".DBB" + text11;
										flag7 = true;
										break;
									case "Word":
									case "Int":
									case "UInt":
									case "S5Time":
										text6 = arrstrFBStaticAddressAbsolutDBNr + ".DBW" + text11;
										flag7 = true;
										break;
									case "DWord":
									case "DInt":
									case "UDInt":
									case "Real":
									case "Time":
										text6 = arrstrFBStaticAddressAbsolutDBNr + ".DBD" + text11;
										flag7 = true;
										break;
									}
									break;
								}
							}
							if (flag7)
							{
								arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = text6;
								arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_Operand[num2]];
								arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
								arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_Operand[num2]];
								intZeigerDBZugriffeFB++;
								if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
								{
									arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								}
							}
							text = "; ";
							if (!((intFBNr >= 1001) & (intFBNr <= 1255)))
							{
								break;
							}
							string text12 = Conversions.ToString(intFBNr);
							string left = text7;
							if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[4], TextCompare: false) == 0)
							{
								arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text12 + ".DBX   23.0";
								arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + "." + arrstr_KeyWords[4];
								arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
								arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + "." + arrstr_KeyWords[4];
								intZeigerDBZugriffeFB++;
								if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
								{
									arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								}
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[5], TextCompare: false) == 0)
							{
								arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text12 + ".DBX   23.1";
								arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + "." + arrstr_KeyWords[5];
								arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
								arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + "." + arrstr_KeyWords[5];
								intZeigerDBZugriffeFB++;
								if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
								{
									arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								}
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[6], TextCompare: false) == 0)
							{
								arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text12 + ".DBX   23.2";
								arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + "." + arrstr_KeyWords[6];
								arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
								arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + "." + arrstr_KeyWords[6];
								intZeigerDBZugriffeFB++;
								if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
								{
									arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								}
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[7], TextCompare: false) == 0)
							{
								arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text12 + ".DBX   23.3";
								arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + "." + arrstr_KeyWords[7];
								arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
								arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + "." + arrstr_KeyWords[7];
								intZeigerDBZugriffeFB++;
								if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
								{
									arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								}
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[13], TextCompare: false) == 0)
							{
								arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text12 + ".DBX   22.1";
								arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + "." + arrstr_KeyWords[13];
								arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
								arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + "." + arrstr_KeyWords[13];
								intZeigerDBZugriffeFB++;
								if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
								{
									arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								}
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[14], TextCompare: false) == 0)
							{
								arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text12 + ".DBX   22.2";
								arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + "." + arrstr_KeyWords[14];
								arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
								arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + "." + arrstr_KeyWords[14];
								intZeigerDBZugriffeFB++;
								if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
								{
									arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								}
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[15], TextCompare: false) == 0)
							{
								arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text12 + ".DBX   22.3";
								arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + "." + arrstr_KeyWords[15];
								arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
								arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + "." + arrstr_KeyWords[15];
								intZeigerDBZugriffeFB++;
								if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
								{
									arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								}
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[16], TextCompare: false) == 0)
							{
								arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text12 + ".DBX   22.6";
								arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + "." + arrstr_KeyWords[16];
								arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
								arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + "." + arrstr_KeyWords[16];
								intZeigerDBZugriffeFB++;
								if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
								{
									arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								}
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[17], TextCompare: false) == 0)
							{
								arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text12 + ".DBX   22.7";
								arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + "." + arrstr_KeyWords[17];
								arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
								arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + "." + arrstr_KeyWords[17];
								intZeigerDBZugriffeFB++;
								if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
								{
									arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								}
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[18], TextCompare: false) == 0)
							{
								arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text12 + ".DBX   23.4";
								arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + "." + arrstr_KeyWords[18];
								arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
								arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + "." + arrstr_KeyWords[18];
								intZeigerDBZugriffeFB++;
								if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
								{
									arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								}
							}
							else if (Operators.CompareString(left, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[21], TextCompare: false) == 0)
							{
								arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = "DB" + text12 + ".DBX   22.4";
								arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = "\"" + arrstrSeqDBName[(int)intFBNr] + "\"." + arrstr_KeyWords[11] + "." + arrstr_KeyWords[21];
								arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrstrSeqDBName[(int)intFBNr];
								arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrstr_KeyWords[11] + "." + arrstr_KeyWords[21];
								intZeigerDBZugriffeFB++;
								if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
								{
									arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								}
							}
							break;
						}
						case "GlobalVariable":
						{
							if (Operators.CompareString(arrParts_strAccessSymbolNameKennung[(int)arrWires_intPartConUID_Operand[num2]], "MehrfachGlobal", TextCompare: false) == 0)
							{
								text7 = arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_Operand[num2]];
								text6 = arrParts_strAccessSymbolNameAbsolut[(int)arrWires_intPartConUID_Operand[num2]];
							}
							else
							{
								text7 = arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_Operand[num2]];
								text6 = arrParts_strAccessSymbolNameAbsolut[(int)arrWires_intPartConUID_Operand[num2]];
							}
							if (Operators.CompareString(arrParts_strAccess_Symbol_Address_Area[(int)arrWires_intPartConUID_Operand[num2]], "DB", TextCompare: false) == 0)
							{
								string text14;
								string text13;
								unchecked
								{
									text13 = Conversions.ToString(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[checked((int)arrWires_intPartConUID_Operand[num2])]) / 8);
									text14 = Conversions.ToString(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[checked((int)arrWires_intPartConUID_Operand[num2])]) % 8);
								}
								switch (arrParts_strAccess_Symbol_Address_Type[(int)arrWires_intPartConUID_Operand[num2]])
								{
								case "Bool":
									text13 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text13)) + text13;
									text6 = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_Operand[num2]] + ".DBX" + text13 + "." + text14;
									break;
								case "Byte":
								case "Char":
								case "SInt":
								case "USInt":
									text13 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text13)) + text13;
									text6 = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_Operand[num2]] + ".DBB" + text13;
									break;
								case "Word":
								case "Int":
								case "UInt":
								case "S5Time":
									text13 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text13)) + text13;
									text6 = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_Operand[num2]] + ".DBW" + text13;
									break;
								case "DWord":
								case "DInt":
								case "UDInt":
								case "Real":
								case "Time":
									text13 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text13)) + text13;
									text6 = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_Operand[num2]] + ".DBD" + text13;
									break;
								default:
									text6 = GetAdressAbsolut(arrParts_strAccessSearchSymbolName[(int)arrWires_intPartConUID_Operand[num2]]);
									break;
								}
								arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = text6;
								arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = text7;
								arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrParts_strAccessSymbolName_Anfang[(int)arrWires_intPartConUID_Operand[num2]];
								arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrParts_strAccessSymbolName_Rest[(int)arrWires_intPartConUID_Operand[num2]];
								intZeigerDBZugriffeFB++;
								if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
								{
									arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
									arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
								}
							}
							else if (Operators.CompareString(text6, "", TextCompare: false) == 0)
							{
								text6 = GetAdressAbsolut(arrParts_strAccessSearchSymbolName[(int)arrWires_intPartConUID_Operand[num2]]);
							}
							text6 = MnemonikAdresse(text6, GUI.bMneInt);
							if (Operators.CompareString(text6, "", TextCompare: false) == 0)
							{
								text6 = text7;
							}
							text = "; ";
							string text9 = text4 + text5 + text6 + text;
							text3 = " Zeile " + text8 + " " + text9 + "   & strOperand";
							break;
						}
						case "LiteralConstant":
							text6 = "";
							if (Operators.CompareString(arrParts_strAccessConstantFormat[(int)arrWires_intPartConUID_Operand[num2]], "Bool", TextCompare: false) == 0)
							{
								if (Operators.CompareString(Strings.LCase(arrParts_strAccessConstant[(int)arrWires_intPartConUID_Operand[num2]]), "false", TextCompare: false) == 0)
								{
									text6 = "M      3.0";
								}
								if (Operators.CompareString(Strings.LCase(arrParts_strAccessConstant[(int)arrWires_intPartConUID_Operand[num2]]), "true", TextCompare: false) == 0)
								{
									text6 = "M      3.1";
								}
							}
							break;
						default:
							text6 = "???";
							break;
						}
					}
					else if (Operators.CompareString(arrParts_strPartGate[num2], "1Contact", TextCompare: false) == 0)
					{
						text7 = " ";
						text6 = "M      3.1";
						text = "; ";
					}
					else
					{
						text7 = " ";
						text6 = "";
					}
					if (flag2)
					{
						text7 = strOperandLADAux;
						text6 = text7;
					}
					if ((Operators.CompareString(arrParts_strPartGate[num2], "Return", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num2], "UReturn", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num2], "CReturn", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num2], "ReturnValue", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num2], "UReturnValue", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strPartGate[num2], "CReturnValue", TextCompare: false) == 0))
					{
						text7 = " ";
						text6 = " ";
					}
					text2 = Conversions.ToString(400);
					if ((Operators.CompareString(text5, "", TextCompare: false) != 0) & !flag3)
					{
						if (Strings.Len(text4) < 6)
						{
							text4 += Strings.Mid("                                                                                ", 1, 6 - Strings.Len(text4));
						}
						flag = false;
						string text9;
						if (flag4)
						{
							text9 = text4 + text5 + text10 + text;
						}
						else
						{
							text9 = ((Operators.CompareString(text6, " ", TextCompare: false) != 0) ? (text4 + text5 + text6 + text) : (text4 + text5 + text));
						}
						if ((Operators.CompareString(text5, "=     ", TextCompare: false) == 0) & flag5)
						{
							string text15 = "      NOT   ; ";
							AwlZielDatei.WriteLine(text15);
							WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text15, ref arrstrSKVerweigung);
						}
						if ((Operators.CompareString(text5, "S     ", TextCompare: false) == 0) & flag5)
						{
							string text15 = "      NOT   ; ";
							AwlZielDatei.WriteLine(text15);
							WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text15, ref arrstrSKVerweigung);
						}
						if ((Operators.CompareString(text5, "R     ", TextCompare: false) == 0) & flag5)
						{
							string text15 = "      NOT   ; ";
							AwlZielDatei.WriteLine(text15);
							WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text15, ref arrstrSKVerweigung);
						}
						text2 = Conversions.ToString(410);
						if (((Operators.CompareString(text5, "=     ", TextCompare: false) == 0) | (Operators.CompareString(text5, "S     ", TextCompare: false) == 0) | (Operators.CompareString(text5, "R     ", TextCompare: false) == 0)) & (Operators.CompareString(arrParts_strAccessScope[(int)arrWires_intPartConUID_Operand[num2]], "GlobalVariable", TextCompare: false) == 0))
						{
							int num8 = (int)Math.Round(Conversion.Val(arrstr_QV[0]));
							num8++;
							arrstr_QV[0] = Conversions.ToString(num8);
							if (num8 > Information.UBound(arrstr_QV))
							{
								arrstr_QV = (string[])Utils.CopyArray(arrstr_QV, new string[num8 + 10000 + 1]);
							}
							arrstr_QV[num8] = text6 + ";" + strFBNrNWNr + ";0";
						}
						text2 = Conversions.ToString(415);
						if ((Strings.InStr(text9, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[7] + ";") > 0) & (Operators.CompareString(text5, "=     ", TextCompare: false) != 0))
						{
							text9 = Strings.Replace(text9, arrstr_KeyWords[7], "c" + arrstr_KeyWords[7]);
						}
						text2 = Conversions.ToString(420);
						if ((Strings.InStr(text9, "AN    #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[20] + ";") > 0) | (Strings.InStr(text9, "UN    #" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[20] + ";") > 0))
						{
							blnSWCheck_PulseOMSync = true;
						}
						text16 = text9;
						if (Strings.Len(text9) > 14)
						{
							if ((Operators.CompareString(Strings.Left(text9, 6), "      ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(text9, 13, 2), "DB", TextCompare: false) == 0))
							{
								text16 = ((!GUI.bMneInt) ? (Strings.Left(text9, 6) + "U     M      3.1; ") : (Strings.Left(text9, 6) + "A     M      3.1; "));
								string text17 = "      " + Strings.Right(text9, Strings.Len(text9) - 6);
								if (Operators.CompareString(Strings.Mid(text17, 7, 1), "O", TextCompare: false) == 0)
								{
									text17 = Strings.Left(text17, 6) + "A" + Strings.Right(text17, Strings.Len(text17) - 7);
								}
								AwlZielDatei.WriteLine(text16);
								WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text16, ref arrstrSKVerweigung);
								if (Strings.InStr(text17, "DBX") > 0)
								{
									int num9 = Strings.InStr(text17, "DBX");
									string text18 = Strings.Left(text17, num9 + 2);
									string text19 = Strings.Right(text17, Strings.Len(text17) - num9 - 2);
									if (Operators.CompareString(Strings.Left(text19, 1), " ", TextCompare: false) != 0)
									{
										text17 = text18 + " " + text19;
									}
								}
								AwlZielDatei.WriteLine(text17);
								WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text17, ref arrstrSKVerweigung);
							}
							else
							{
								if (Strings.InStr(text9, "DBX") > 0)
								{
									int num9 = Strings.InStr(text9, "DBX");
									string text18 = Strings.Left(text9, num9 + 2);
									string text19 = Strings.Right(text9, Strings.Len(text9) - num9 - 2);
									if (Operators.CompareString(Strings.Left(text19, 1), " ", TextCompare: false) != 0)
									{
										text9 = text18 + " " + text19;
									}
								}
								AwlZielDatei.WriteLine(text9);
								text2 = Conversions.ToString(424);
								WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text9, ref arrstrSKVerweigung);
								text2 = Conversions.ToString(425);
							}
						}
						else
						{
							if (Strings.InStr(text9, "DBX") > 0)
							{
								int num9 = Strings.InStr(text9, "DBX");
								string text18 = Strings.Left(text9, num9 + 2);
								string text19 = Strings.Right(text9, Strings.Len(text9) - num9 - 2);
								if (Operators.CompareString(Strings.Left(text19, 1), " ", TextCompare: false) != 0)
								{
									text9 = text18 + " " + text19;
								}
							}
							if (Strings.InStr(text9, "DBX") > 0)
							{
								int num9 = Strings.InStr(text9, "DBX");
								string text18 = Strings.Left(text9, num9 + 2);
								string text19 = Strings.Right(text9, Strings.Len(text9) - num9 - 2);
								if (Operators.CompareString(Strings.Left(text19, 1), " ", TextCompare: false) != 0)
								{
									text9 = text18 + " " + text19;
								}
							}
							AwlZielDatei.WriteLine(text9);
							WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text9, ref arrstrSKVerweigung);
						}
						text2 = Conversions.ToString(430);
						if (flag6)
						{
							text16 = text9;
							text9 = string.Concat(str1: (!GUI.bMneInt) ? "U" : "A", str0: Strings.Left(text16, 6), str2: Strings.Right(text16, Strings.Len(text16) - 7));
							AwlZielDatei.WriteLine(text9);
							WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text9, ref arrstrSKVerweigung);
						}
						text2 = Conversions.ToString(500);
						if (Strings.InStr(text9, "=     #message.no_") > 0)
						{
							string text17 = "";
							for (int k = Strings.Len(text9) - 1; k >= 1; k += -1)
							{
								text16 = Strings.Mid(text9, k, 1);
								string left2 = text16;
								if (Operators.CompareString(left2, "0", TextCompare: false) >= 0 && Operators.CompareString(left2, "9", TextCompare: false) <= 0)
								{
									text17 = text16 + text17;
								}
								else if (Operators.CompareString(left2, ";", TextCompare: false) != 0)
								{
									break;
								}
							}
							if (Operators.CompareString(strMessageNo, "", TextCompare: false) == 0)
							{
								strMessageNo = text17;
							}
							else
							{
								strMessageNo = strMessageNo + ";" + text17;
							}
						}
						text3 = " Zeile " + text8 + " " + text9 + "   " + text7;
						if (blnDetailausgabe)
						{
							GUI.AddListboxDetail(text3, Clear: false);
						}
						InfoZielDatei.WriteLine(text3);
					}
					strPartConPinName_InNr = arrWires_strPartConPinName_InNr[num2];
					text2 = Conversions.ToString(600);
					intZeigerAWLNextLine++;
					num2 = (int)arrWireAWLKorr[(int)intZeigerAWLNextLine];
				}
				while (num2 > 0);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text3 = "Error: 213," + text2 + "," + Conversions.ToString(intFBNr) + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text3, Clear: false);
				}
				GUI.AddListBoxStatus(text3, Clear: false);
				InfoZielDatei.WriteLine(text3);
				string value = "-----------------------------------------------------";
				InfoZielDatei.WriteLine(value);
				value = "Abort: generating STL-Code " + Typ + " " + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible (DiagGen #213)";
				InfoZielDatei.WriteLine(value);
				if (Operators.CompareString(Typ, "FB", TextCompare: false) == 0)
				{
					value = "-----------------------------------------------------";
					ErrorZielDatei.WriteLine(value);
					value = "Abort: generating STL-Code FB" + Conversions.ToString(FBNr) + " network " + Conversions.ToString(NWNr) + " not possible (DiagGen #213)";
					ErrorZielDatei.WriteLine(value);
				}
				result = Conversions.ToString(Value: false);
				ProjectData.ClearProjectError();
				goto IL_3538;
			}
			text16 = strFBNrNWNr;
			result = Conversions.ToString(Value: true);
			goto IL_3538;
		}
		IL_3538:
		return result;
	}

	private string GetAdressAbsolut(string strSymbol)
	{
		string result = "";
		checked
		{
			int num = (int)lngAnzahlTags;
			for (int i = 1; i <= num; i++)
			{
				if (Operators.CompareString(arrTags_strSymbol[i], strSymbol, TextCompare: false) == 0)
				{
					Strings.Left(arrTags_strAddressAWL[i], 1);
					result = ((!((Operators.CompareString(Strings.Left(arrTags_strAddressAWL[i], 1), "E", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(arrTags_strAddressAWL[i], 1), "I", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(arrTags_strAddressAWL[i], 1), "A", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(arrTags_strAddressAWL[i], 1), "Q", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(arrTags_strAddressAWL[i], 1), "M", TextCompare: false) == 0))) ? arrTags_strAddressAWL[i] : (Strings.Left(arrTags_strAddressAWL[i], 2) + Strings.Right(arrTags_strAddressAWL[i], Strings.Len(arrTags_strAddressAWL[i]) - 3)));
				}
			}
			return result;
		}
	}

	public string GetDBVariableNameComment(ref StreamWriter InfoZielDatei, ref ReadOnlyCollection<string> Filelist, string strQuellXML, string strVariableName, ref string[] arrstr_Sprachkennungen, ref string[] arrstrComment)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlDocument xmlDocument2 = new XmlDocument();
		string text = "";
		bool flag = false;
		string text2 = "";
		bool flag2 = false;
		string result;
		checked
		{
			if (Operators.CompareString(Strings.Mid(strVariableName, Strings.Len(strVariableName), 1), "]", TextCompare: false) != 0)
			{
				text = strVariableName;
			}
			else
			{
				for (int i = Strings.Len(strVariableName); i >= 1; i += -1)
				{
					if (flag2)
					{
						text = Strings.Mid(strVariableName, i, 1) + text;
					}
					if (flag)
					{
						string left = Strings.Mid(strVariableName, i, 1);
						if (Operators.CompareString(left, "0", TextCompare: false) >= 0 && Operators.CompareString(left, "9", TextCompare: false) <= 0)
						{
							text2 = Strings.Mid(strVariableName, i, 1) + text2;
						}
						else
						{
							flag = false;
						}
					}
					if (Operators.CompareString(Strings.Mid(strVariableName, i, 1), "[", TextCompare: false) == 0)
					{
						flag2 = true;
						flag = false;
					}
					if (Operators.CompareString(Strings.Mid(strVariableName, i, 1), "]", TextCompare: false) == 0)
					{
						flag = true;
					}
				}
			}
			text = text;
			strVariableName = strVariableName;
			Conversions.ToString(DateAndTime.Now);
			blnDetailausgabe = GUI.cbExtOutput.Checked;
			blnStatusausgabe = GUI.cbExtOutput.Checked;
			long num = 0L;
			string text3 = "";
			try
			{
				xmlDocument.Load(strQuellXML);
				num = 1L;
				XmlNamespaceManager ns = new XmlNamespaceManager(xmlDocument.NameTable);
				ns.AddNamespace("ns", "");
				ns.AddNamespace("nsAWL", strAddNamespaceNsAWL);
				ns.AddNamespace("nsKOP", strAddNamespaceNsKOP);
				ns.AddNamespace("nsIF", strAddNamespaceNsIF);
				num = 2L;
				string name = xmlDocument.LastChild.LastChild.Name;
				XmlNode xmlNode = xmlDocument.DocumentElement.SelectNodes(".//" + name + "/AttributeList")[0];
				string text4 = ".//nsIF";
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("Interface", ns)[0].SelectNodes(text4 + ":Sections", ns);
				int count = xmlNodeList.Count;
				XmlNode node = xmlNodeList[0];
				XmlNodeList xmlNodeList2 = node.SelectNodes(text4 + ":Section", ns);
				count = xmlNodeList2.Count;
				int num2 = xmlNodeList2.Count - 1;
				string xMLInfoNS2 = default;
				string innerText = default;
				for (int i = 0; i <= num2; i++)
				{
					XmlNode node2 = xmlNodeList2[i];
					if (Operators.CompareString(GetXMLInfoNS(ref ns, ref node, "", text4 + ":Section", "Name", i + 1), "Static", TextCompare: false) != 0)
					{
						continue;
					}
					int num3 = Conversions.ToInteger(GetXMLInfoNS(ref ns, ref node2, "", text4 + ":Member", "", 0));
					node2.SelectNodes(text4 + ":Section", ns);
					int num4 = 0;
					int num5 = num3;
					for (int j = 1; j <= num5; j++)
					{
						XmlNode node3 = node2.SelectNodes(text4 + ":Member", ns)[j - 1];
						string text5 = GetXMLInfoNS(ref ns, ref node2, "", text4 + ":Member", "Name", j);
						if (Operators.CompareString(text, text5, TextCompare: false) == 0)
						{
							string xMLInfoNS = GetXMLInfoNS(ref ns, ref node2, "", text4 + ":Member", "Datatype", j);
							int num6 = Conversions.ToInteger(GetXMLInfoNS(ref ns, ref node3, "nsIF:Comment", "nsIF:MultiLanguageText", "Lang", 0));
							bool flag3 = false;
							int num7 = num6;
							for (int k = 1; k <= num7; k++)
							{
								xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node3, "", text4 + ":MultiLanguageText", "Lang", k);
								innerText = node3.SelectNodes(text4 + ":MultiLanguageText", ns)[k - 1].InnerText;
								innerText = Strings.Replace(innerText, "\r\n", " ");
								if (Operators.CompareString(xMLInfoNS2, strAkutelleMultiLanguage, TextCompare: false) == 0)
								{
									text3 = innerText;
									flag3 = true;
								}
								int num8 = Information.UBound(arrstr_Sprachkennungen);
								for (int l = 1; l <= num8; l++)
								{
									if (Operators.CompareString(arrstr_Sprachkennungen[l], xMLInfoNS2, TextCompare: false) == 0)
									{
										arrstrComment[l] = xMLInfoNS2 + ": " + innerText;
										break;
									}
								}
								if (!flag3)
								{
									text3 = "";
								}
							}
							num4 = Conversions.ToInteger(GetXMLInfoNS(ref ns, ref node3, "", text4 + ":Subelement", "", 0));
							int num9 = num4;
							for (int m = 1; m <= num9; m++)
							{
								string xMLInfoNS3 = GetXMLInfoNS(ref ns, ref node3, "", text4 + ":Subelement", "Path", m);
								Conversions.ToString(0);
								if (Operators.CompareString(xMLInfoNS3, text2, TextCompare: false) != 0)
								{
									continue;
								}
								XmlNode node4 = node3.SelectNodes(text4 + ":Subelement", ns)[m - 1];
								string xMLInfoNS4 = GetXMLInfoNS(ref ns, ref node4, "", text4 + ":MultiLanguageText", "", 0);
								flag3 = false;
								int num10 = Conversions.ToInteger(xMLInfoNS4);
								for (int k = 1; k <= num10; k++)
								{
									xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node4, "", text4 + ":MultiLanguageText", "Lang", k);
									innerText = node4.SelectNodes(text4 + ":MultiLanguageText", ns)[k - 1].InnerText;
									if (Strings.InStr(innerText, "\r\n") > 0)
									{
										innerText = innerText;
									}
									innerText = Strings.Replace(innerText, "\r\n", " ");
									if (Operators.CompareString(xMLInfoNS2, strAkutelleMultiLanguage, TextCompare: false) == 0)
									{
										text3 = innerText;
										flag3 = true;
									}
									int num11 = Information.UBound(arrstr_Sprachkennungen);
									for (int l = 1; l <= num11; l++)
									{
										if (Operators.CompareString(arrstr_Sprachkennungen[l], xMLInfoNS2, TextCompare: false) == 0)
										{
											arrstrComment[l] = xMLInfoNS2 + ": " + innerText;
											break;
										}
									}
									if (!flag3)
									{
										text3 = "";
									}
								}
								break;
							}
							break;
						}
						count = 1;
						string text6 = "";
						string text7 = "";
						flag2 = false;
						if (Operators.CompareString(text5, "s_Job", TextCompare: false) == 0)
						{
							text5 = text5;
						}
						if (Strings.Len(text) > Strings.Len(text5) && Operators.CompareString(text5, Strings.Mid(text, count, Strings.Len(text5)), TextCompare: false) == 0)
						{
							string xMLInfoNS = GetXMLInfoNS(ref ns, ref node2, "", text4 + ":Member", "Datatype", j);
							text6 = Strings.Right(text, Strings.Len(text) - Strings.Len(text5) - 1);
							if (Operators.CompareString(xMLInfoNS, "Struct", TextCompare: false) == 0)
							{
								XmlNode node5 = node2.SelectNodes(text4 + ":Member", ns)[j - 1];
								int num12 = Conversions.ToInteger(GetXMLInfoNS(ref ns, ref node5, "", text4 + ":Member", "", 0));
								for (int m = 1; m <= num12; m++)
								{
									XmlNode node6 = node5.SelectNodes(text4 + ":Member", ns)[m - 1];
									text5 = GetXMLInfoNS(ref ns, ref node5, "", text4 + ":Member", "Name", m);
									if (Operators.CompareString(text6, text5, TextCompare: false) != 0)
									{
										continue;
									}
									xMLInfoNS = GetXMLInfoNS(ref ns, ref node5, "", text4 + ":Member", "Datatype", m);
									num3 = Conversions.ToInteger(GetXMLInfoNS(ref ns, ref node6, text4 + ":Comment", text4 + ":MultiLanguageText", "Lang", 0));
									num4 = Conversions.ToInteger(GetXMLInfoNS(ref ns, ref node3, "", text4 + ":Subelement", "", 0));
									int num13 = num4;
									for (int k = 1; k <= num13; k++)
									{
										string xMLInfoNS5 = GetXMLInfoNS(ref ns, ref node3, "", text4 + ":Subelement", "Path", k);
										Conversions.ToString(0);
										if (Operators.CompareString(xMLInfoNS5, text2, TextCompare: false) != 0)
										{
											continue;
										}
										XmlNode node7 = node3.SelectNodes(text4 + ":Subelement", ns)[k - 1];
										string xMLInfoNS6 = GetXMLInfoNS(ref ns, ref node7, "", text4 + ":MultiLanguageText", "", 0);
										bool flag3 = false;
										int num14 = Conversions.ToInteger(xMLInfoNS6);
										for (int l = 1; l <= num14; l++)
										{
											xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node7, "", text4 + ":MultiLanguageText", "Lang", l);
											innerText = node7.SelectNodes(text4 + ":MultiLanguageText", ns)[l - 1].InnerText;
											if (Strings.InStr(innerText, "\r\n") > 0)
											{
												innerText = innerText;
											}
											innerText = Strings.Replace(innerText, "\r\n", " ");
											if (Operators.CompareString(xMLInfoNS2, strAkutelleMultiLanguage, TextCompare: false) == 0)
											{
												text3 = innerText;
												flag3 = true;
											}
											int num15 = Information.UBound(arrstr_Sprachkennungen);
											for (int n = 1; n <= num15; n++)
											{
												if (Operators.CompareString(arrstr_Sprachkennungen[n], xMLInfoNS2, TextCompare: false) == 0)
												{
													arrstrComment[n] = xMLInfoNS2 + ": " + innerText;
													break;
												}
											}
											if (!flag3)
											{
												text3 = "";
											}
										}
										break;
									}
									if (num4 == 0)
									{
										bool flag3 = false;
										int num16 = num3;
										for (int k = 1; k <= num16; k++)
										{
											xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node6, "", text4 + ":MultiLanguageText", "Lang", k);
											innerText = node6.SelectNodes(text4 + ":MultiLanguageText", ns)[k - 1].InnerText;
											if (Strings.InStr(innerText, "\r\n") > 0)
											{
												innerText = innerText;
											}
											innerText = Strings.Replace(innerText, "\r\n", " ");
											if (Operators.CompareString(xMLInfoNS2, strAkutelleMultiLanguage, TextCompare: false) == 0)
											{
												text3 = innerText;
												flag3 = true;
											}
											int num17 = Information.UBound(arrstr_Sprachkennungen);
											for (int l = 1; l <= num17; l++)
											{
												if (Operators.CompareString(arrstr_Sprachkennungen[l], xMLInfoNS2, TextCompare: false) == 0)
												{
													arrstrComment[l] = xMLInfoNS2 + ": " + innerText;
													break;
												}
											}
											if (!flag3)
											{
												text3 = "";
											}
										}
									}
									flag2 = true;
									break;
								}
							}
							else
							{
								int num18 = Filelist.Count - 1;
								for (int num19 = 0; num19 <= num18; num19++)
								{
									if (Operators.CompareString(Strings.Right(Filelist[num19], 4).ToUpper(), ".XML", TextCompare: false) == 0)
									{
										string text8 = Filelist[num19];
										text7 = "";
										int num20 = Strings.Len(text8) - 1;
										for (int k = 0; k <= num20; k++)
										{
											name = Strings.Mid(text8, Strings.Len(text8) - k, 1);
											if (Operators.CompareString(name, "\\", TextCompare: false) == 0)
											{
												break;
											}
											text7 = name + text7;
										}
									}
									string left2 = Strings.Left(text7, Strings.Len(text7) - 4);
									name = Strings.Mid(xMLInfoNS, 2, Strings.Len(xMLInfoNS) - 2);
									if (Operators.CompareString(left2, Strings.Mid(xMLInfoNS, 2, Strings.Len(xMLInfoNS) - 2), TextCompare: false) != 0)
									{
										continue;
									}
									string XMLFile = Filelist[num19];
									if (!CheckLoadXMLFile(ref XMLFile, ref InfoZielDatei))
									{
										continue;
									}
									xmlDocument2.Load(Filelist[num19]);
									num = 11L;
									XmlNamespaceManager ns2 = new XmlNamespaceManager(xmlDocument2.NameTable);
									ns2.AddNamespace("ns", "");
									ns2.AddNamespace("nsAWL", strAddNamespaceNsAWL);
									ns2.AddNamespace("nsKOP", strAddNamespaceNsKOP);
									ns2.AddNamespace("nsIF", strAddNamespaceNsIF);
									intFBNr = 263L;
									XmlNode xmlNode2 = xmlDocument2.DocumentElement.SelectNodes(".//SW.Types.PlcStruct/AttributeList")[0];
									num = 14L;
									string text9 = ".//nsIF";
									XmlNodeList xmlNodeList3 = xmlNode2.SelectNodes("Interface", ns2)[0].SelectNodes(text9 + ":Sections", ns2);
									count = xmlNodeList3.Count;
									XmlNode node8 = xmlNodeList3[0];
									XmlNodeList xmlNodeList4 = node8.SelectNodes(text9 + ":Section", ns2);
									count = xmlNodeList4.Count;
									num = 15L;
									int num21 = xmlNodeList4.Count - 1;
									for (int num22 = 0; num22 <= num21; num22++)
									{
										XmlNode node9 = xmlNodeList4[num22];
										if (Operators.CompareString(GetXMLInfoNS(ref ns2, ref node8, "", text9 + ":Section", "Name", num22 + 1), "None", TextCompare: false) != 0)
										{
											continue;
										}
										num3 = Conversions.ToInteger(GetXMLInfoNS(ref ns2, ref node9, "", text9 + ":Member", "", 0));
										node9.SelectNodes(text9 + ":Section", ns2);
										int num23 = num3;
										for (int m = 1; m <= num23; m++)
										{
											XmlNodeList xmlNodeList5 = node9.SelectNodes(text9 + ":Member", ns2);
											XmlNode node10 = xmlNodeList5[m - 1];
											text5 = GetXMLInfoNS(ref ns2, ref node9, "", text9 + ":Member", "Name", m);
											xMLInfoNS = GetXMLInfoNS(ref ns2, ref node9, "", text9 + ":Member", "Datatype", m);
											if (Operators.CompareString(text6, text5, TextCompare: false) != 0)
											{
												continue;
											}
											string left3 = xMLInfoNS;
											if (Operators.CompareString(Strings.Left(xMLInfoNS, 5), "Array", TextCompare: false) == 0)
											{
												left3 = "Array";
											}
											bool flag3;
											if (Operators.CompareString(left3, "Array", TextCompare: false) == 0)
											{
												string text10 = "";
												bool flag4 = false;
												for (int l = Strings.Len(strVariableName) - 1; l >= 1; l += -1)
												{
													if (Operators.CompareString(Strings.Mid(strVariableName, l, 1), "[", TextCompare: false) != 0)
													{
														text10 = Strings.Mid(strVariableName, l, 1) + text10;
														continue;
													}
													flag4 = true;
													break;
												}
												if (!flag4)
												{
													text10 = "";
												}
												num4 = Conversions.ToInteger(GetXMLInfoNS(ref ns, ref node10, "", text4 + ":Subelement", "", 0));
												int num24 = num4;
												for (int l = 1; l <= num24; l++)
												{
													string xMLInfoNS7 = GetXMLInfoNS(ref ns, ref node10, "", text4 + ":Subelement", "Path", l);
													Conversions.ToString(0);
													if (Operators.CompareString(xMLInfoNS7, text10, TextCompare: false) != 0)
													{
														continue;
													}
													XmlNode node11 = node10.SelectNodes(text4 + ":Subelement", ns)[l - 1];
													string xMLInfoNS8 = GetXMLInfoNS(ref ns, ref node11, "", text4 + ":MultiLanguageText", "", 0);
													flag3 = false;
													int num25 = Conversions.ToInteger(xMLInfoNS8);
													for (int k = 1; k <= num25; k++)
													{
														xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node11, "", text4 + ":MultiLanguageText", "Lang", k);
														innerText = node11.SelectNodes(text4 + ":MultiLanguageText", ns)[k - 1].InnerText;
														if (Strings.InStr(innerText, "\r\n") > 0)
														{
															innerText = innerText;
														}
														innerText = Strings.Replace(innerText, "\r\n", " ");
														if (Operators.CompareString(xMLInfoNS2, strAkutelleMultiLanguage, TextCompare: false) == 0)
														{
															text3 = innerText;
															flag2 = true;
															flag3 = true;
														}
														int num26 = Information.UBound(arrstr_Sprachkennungen);
														for (int num27 = 1; num27 <= num26; num27++)
														{
															if (Operators.CompareString(arrstr_Sprachkennungen[num27], xMLInfoNS2, TextCompare: false) == 0)
															{
																arrstrComment[num27] = xMLInfoNS2 + ": " + innerText;
																break;
															}
														}
														flag2 = true;
														if (!flag3)
														{
															text3 = "";
														}
													}
													break;
												}
												if (Operators.CompareString(text3, "", TextCompare: false) != 0)
												{
													continue;
												}
												string xMLInfoNS9 = GetXMLInfoNS(ref ns, ref node10, "", text4 + ":MultiLanguageText", "", 0);
												flag3 = false;
												int num28 = Conversions.ToInteger(xMLInfoNS9);
												for (int k = 1; k <= num28; k++)
												{
													string xMLInfoNS10 = GetXMLInfoNS(ref ns, ref node10, "", text4 + ":MultiLanguageText", "Lang", k);
													string text11 = node10.SelectNodes(text4 + ":MultiLanguageText", ns)[k - 1].InnerText;
													if (Strings.InStr(text11, "\r\n") > 0)
													{
														text11 = text11;
													}
													text11 = Strings.Replace(text11, "\r\n", " ");
													if (Operators.CompareString(xMLInfoNS10, strAkutelleMultiLanguage, TextCompare: false) == 0)
													{
														text3 = text11;
														flag2 = true;
														flag3 = true;
													}
													int num29 = Information.UBound(arrstr_Sprachkennungen);
													for (int num30 = 1; num30 <= num29; num30++)
													{
														if (Operators.CompareString(arrstr_Sprachkennungen[num30], xMLInfoNS2, TextCompare: false) == 0)
														{
															arrstrComment[num30] = xMLInfoNS2 + ": " + innerText;
															break;
														}
													}
													flag2 = true;
													if (!flag3)
													{
														text3 = "";
													}
												}
												continue;
											}
											XmlNode node12 = xmlNodeList5[m - 1];
											string xMLInfoNS11 = GetXMLInfoNS(ref ns, ref node12, "", text4 + ":MultiLanguageText", "", 0);
											flag3 = false;
											int num31 = Conversions.ToInteger(xMLInfoNS11);
											for (int k = 1; k <= num31; k++)
											{
												xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node12, "", text4 + ":MultiLanguageText", "Lang", k);
												innerText = node12.SelectNodes(text4 + ":MultiLanguageText", ns)[k - 1].InnerText;
												if (Strings.InStr(innerText, "\r\n") > 0)
												{
													innerText = innerText;
												}
												innerText = Strings.Replace(innerText, "\r\n", " ");
												if (Operators.CompareString(xMLInfoNS2, strAkutelleMultiLanguage, TextCompare: false) == 0)
												{
													text3 = innerText;
													flag2 = true;
													flag3 = true;
												}
												int num32 = Information.UBound(arrstr_Sprachkennungen);
												for (int num33 = 1; num33 <= num32; num33++)
												{
													if (Operators.CompareString(arrstr_Sprachkennungen[num33], xMLInfoNS2, TextCompare: false) == 0)
													{
														arrstrComment[num33] = xMLInfoNS2 + ": " + innerText;
														break;
													}
												}
												flag2 = true;
												if (!flag3)
												{
													text3 = "";
												}
											}
											flag2 = true;
											break;
										}
									}
								}
							}
						}
						if (flag2)
						{
							break;
						}
					}
				}
				num = 21L;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text12 = "Error: 262," + Conversions.ToString(num) + "," + Conversions.ToString(intFBNr) + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text12, Clear: false);
				}
				GUI.AddListBoxStatus(text12, Clear: false);
				InfoZielDatei.WriteLine(text12);
				result = "";
				ProjectData.ClearProjectError();
				goto IL_12d8;
			}
			result = text3;
			goto IL_12d8;
		}
		IL_12d8:
		return result;
	}

	private string WriteAWLMoveBefehl(StreamWriter AwlZielDatei, ref StreamWriter InfoZielDatei, ref StreamWriter ErrorZielDatei, int intPartConUId, bool blnWithJump, string[] arrstr_DBZugriffeFBAbsolut, string[] arrstr_DBZugriffeFBSymb, string[] arrstr_DBZugriffeFBSymbDBName, string[] arrstr_DBZugriffeFBSymbVariableName, ref int intZeigerDBZugriffeFB, string strSprungmarkeNW, ref string[] arrstr_KeyWords, ref string[,] arrstrFB, ref string[,] arrstrFBInfo, ref string[,] arrstrFBInfoZ, ref long[,] arrlngFBInfo, ref long[,] arrlngFBInfoZ, ref string[,] arrstrSKInfo, ref string[,] arrstrSKInfoZ, ref long[,] arrlngSKInfo, ref long[,] arrlngSKInfoZ, ref string[,] arrstrSKVerweigung)
	{
		string text = null;
		text = " ";
		checked
		{
			switch (arrParts_strAccessScope[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]])
			{
			case "LiteralConstant":
			{
				string left = arrParts_strAccessConstantFormat[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]];
				text = ((Operators.CompareString(left, "DecSigned", TextCompare: false) != 0) ? arrParts_strAccessConstant[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]] : arrParts_strAccessConstant[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]]);
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					text = "0";
				}
				break;
			}
			case "LocalVariable":
			{
				string text2 = "#" + arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]];
				text = text2;
				break;
			}
			case "GlobalVariable":
			{
				string text2 = ((Operators.CompareString(arrParts_strAccessSymbolNameKennung[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]], "MehrfachGlobal", TextCompare: false) != 0) ? arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]] : arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]]);
				if (Operators.CompareString(arrParts_strAccess_Symbol_Address_Area[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]], "DB", TextCompare: false) == 0)
				{
					string text4;
					string text3;
					unchecked
					{
						text3 = Conversions.ToString(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[checked((int)arrWires_intPartConUID_In_IdentCon[intPartConUId])]) / 8);
						text4 = Conversions.ToString(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[checked((int)arrWires_intPartConUID_In_IdentCon[intPartConUId])]) % 8);
					}
					switch (arrParts_strAccess_Symbol_Address_Type[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]])
					{
					case "Bool":
						text3 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text3)) + text3;
						text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]] + ".DBX" + text3 + "." + text4;
						break;
					case "Byte":
					case "Char":
					case "SInt":
					case "USInt":
						text3 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text3)) + text3;
						text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]] + ".DBB" + text3;
						break;
					case "Word":
					case "Int":
					case "UInt":
					case "S5Time":
						text3 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text3)) + text3;
						text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]] + ".DBW" + text3;
						break;
					case "DWord":
					case "DInt":
					case "UDInt":
					case "Real":
					case "Time":
						text3 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text3)) + text3;
						text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]] + ".DBD" + text3;
						break;
					default:
						text = GetAdressAbsolut(arrParts_strAccessSearchSymbolName[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]]);
						break;
					}
					arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = text;
					arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = text2;
					arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrParts_strAccessSymbolName_Anfang[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]];
					arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrParts_strAccessSymbolName_Rest[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]];
					intZeigerDBZugriffeFB++;
					if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
					{
						arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
					}
				}
				else
				{
					text = GetAdressAbsolut(arrParts_strAccessSearchSymbolName[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]]);
				}
				text = MnemonikAdresse(text, GUI.bMneInt);
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					text = text2;
				}
				break;
			}
			case "TypedConstant":
				text = arrParts_strAccessConstant[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]];
				break;
			default:
				text = arrParts_strAccessConstant[(int)arrWires_intPartConUID_In_IdentCon[intPartConUId]];
				break;
			}
			string text5 = text;
			text = " ";
			string left2 = arrParts_strAccessScope[(int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId]];
			if (Operators.CompareString(left2, "LocalVariable", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left2, "GlobalVariable", TextCompare: false) == 0)
				{
					string text2 = ((Operators.CompareString(arrParts_strAccessSymbolNameKennung[(int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId]], "MehrfachGlobal", TextCompare: false) != 0) ? arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId]] : arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId]]);
					if (Operators.CompareString(arrParts_strAccess_Symbol_Address_Area[(int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId]], "DB", TextCompare: false) == 0)
					{
						string text4;
						string text3;
						unchecked
						{
							text3 = Conversions.ToString(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[checked((int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId])]) / 8);
							text4 = Conversions.ToString(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[checked((int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId])]) % 8);
						}
						switch (arrParts_strAccess_Symbol_Address_Type[(int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId]])
						{
						case "Bool":
							text3 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text3)) + text3;
							text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId]] + ".DBX" + text3 + "." + text4;
							break;
						case "Byte":
						case "Char":
						case "SInt":
						case "USInt":
							text3 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text3)) + text3;
							text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId]] + ".DBB" + text3;
							break;
						case "Word":
						case "Int":
						case "UInt":
						case "S5Time":
							text3 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text3)) + text3;
							text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId]] + ".DBW" + text3;
							break;
						case "DWord":
						case "DInt":
						case "UDInt":
						case "Real":
						case "Time":
							text3 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text3)) + text3;
							text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId]] + ".DBD" + text3;
							break;
						default:
							text = GetAdressAbsolut(arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId]]);
							break;
						}
						arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = text;
						arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = text2;
						arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrParts_strAccessSymbolName_Anfang[(int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId]];
						arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrParts_strAccessSymbolName_Rest[(int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId]];
						intZeigerDBZugriffeFB++;
						if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
						{
							arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
							arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
							arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
							arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						}
					}
					else
					{
						text = GetAdressAbsolut(text2);
					}
					text = MnemonikAdresse(text, GUI.bMneInt);
					if (Operators.CompareString(text, "", TextCompare: false) == 0)
					{
						text = text2;
					}
				}
				else
				{
					text = " ";
				}
			}
			else
			{
				string text2 = "#" + arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_Out1_IdentCon[intPartConUId]];
				text = text2;
			}
			string text6 = text;
			if (blnWithJump)
			{
				intZaehlerGenerieteLabels++;
				string text7 = Conversions.ToString(intZaehlerGenerieteLabels);
				int num = 2 - Strings.Len(text7);
				for (int i = 0; i <= num; i++)
				{
					text7 = "0" + text7;
				}
				text7 = "_" + text7;
				string text8 = ((!GUI.bMneInt) ? ("      SPBNB " + text7 + "; ") : ("      JNB   " + text7 + "; "));
				AwlZielDatei.WriteLine(text8);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text8, ref arrstrSKVerweigung);
				string text9 = Conversions.ToString(intLADZeile);
				string text10 = " Zeile " + text9 + " " + text8;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text10, Clear: false);
				}
				InfoZielDatei.WriteLine(text10);
				text8 = strSprungmarkeNW + "L     " + text5 + "; ";
				AwlZielDatei.WriteLine(text8);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text8, ref arrstrSKVerweigung);
				intLADZeile++;
				text9 = Conversions.ToString(intLADZeile);
				text10 = " Zeile " + text9 + " " + text8;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text10, Clear: false);
				}
				InfoZielDatei.WriteLine(text10);
				text8 = "      T     " + text6 + "; ";
				AwlZielDatei.WriteLine(text8);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text8, ref arrstrSKVerweigung);
				intLADZeile++;
				text9 = Conversions.ToString(intLADZeile);
				text10 = " Zeile " + text9 + " " + text8;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text10, Clear: false);
				}
				InfoZielDatei.WriteLine(text10);
				if (!blnSWCheck_PulseOMSync & (Operators.CompareString(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[19], TextCompare: false) == 0))
				{
					blnSWCheck_PulseOMSync_AnfMeld = true;
				}
				text8 = text7 + ": NOP   0; ";
				AwlZielDatei.WriteLine(text8);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text8, ref arrstrSKVerweigung);
				intLADZeile++;
				text9 = Conversions.ToString(intLADZeile);
				text10 = " Zeile " + text9 + " " + text8;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text10, Clear: false);
				}
				InfoZielDatei.WriteLine(text10);
			}
			else
			{
				string text8 = strSprungmarkeNW + "L     " + text5 + "; ";
				AwlZielDatei.WriteLine(text8);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text8, ref arrstrSKVerweigung);
				intLADZeile++;
				string text9 = Conversions.ToString(intLADZeile);
				string text10 = " Zeile " + text9 + " " + text8;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text10, Clear: false);
				}
				InfoZielDatei.WriteLine(text10);
				text8 = "      T     " + text6 + "; ";
				AwlZielDatei.WriteLine(text8);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text8, ref arrstrSKVerweigung);
				intLADZeile++;
				text9 = Conversions.ToString(intLADZeile);
				text10 = " Zeile " + text9 + " " + text8;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text10, Clear: false);
				}
				InfoZielDatei.WriteLine(text10);
				if (!blnSWCheck_PulseOMSync & (Operators.CompareString(text6, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[19], TextCompare: false) == 0))
				{
					blnSWCheck_PulseOMSync_AnfMeld = true;
				}
			}
			blnSWCheck_PulseOMSync = false;
			return Conversions.ToString(Value: true);
		}
	}

	private string WriteAWLReturnBefehl(ref StreamWriter AwlZielDatei, ref StreamWriter InfoZielDatei, ref StreamWriter ErrorZielDatei, int intPartConUId, ref string[] arrstr_KeyWords, ref string[,] arrstrFB, ref string[,] arrstrFBInfo, ref string[,] arrstrFBInfoZ, ref long[,] arrlngFBInfo, ref long[,] arrlngFBInfoZ, ref string[,] arrstrSKInfo, ref string[,] arrstrSKInfoZ, ref long[,] arrlngSKInfo, ref long[,] arrlngSKInfoZ, ref string[,] arrstrSKVerweigung)
	{
		string text = "      SAVE  ; ";
		AwlZielDatei.WriteLine(text);
		WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text, ref arrstrSKVerweigung);
		string text2 = Conversions.ToString(intLADZeile);
		string text3 = " Zeile " + text2 + " " + text;
		if (blnDetailausgabe)
		{
			GUI.AddListboxDetail(text3, Clear: false);
		}
		InfoZielDatei.WriteLine(text3);
		text = ((!GUI.bMneInt) ? "      BEB    ; " : "      BEC    ; ");
		AwlZielDatei.WriteLine(text);
		WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text, ref arrstrSKVerweigung);
		checked
		{
			intLADZeile++;
			text2 = Conversions.ToString(intLADZeile);
			text3 = " Zeile " + text2 + " " + text;
			if (blnDetailausgabe)
			{
				GUI.AddListboxDetail(text3, Clear: false);
			}
			InfoZielDatei.WriteLine(text3);
			blnSWCheck_PulseOMSync = false;
			return Conversions.ToString(Value: true);
		}
	}

	private string WriteAWLJmpList(ref StreamWriter AwlZielDatei, ref StreamWriter InfoZielDatei, ref StreamWriter ErrorZielDatei, int intPartConUId, ref string[,] arrstrStepNr_Comment, ref string[] arrstr_KeyWords, ref string[,] arrstrFB, ref string[,] arrstrFBInfo, ref string[,] arrstrFBInfoZ, ref long[,] arrlngFBInfo, ref long[,] arrlngFBInfoZ, ref string[,] arrstrSKInfo, ref string[,] arrstrSKInfoZ, ref long[,] arrlngSKInfo, ref long[,] arrlngSKInfoZ, ref string[,] arrstrSKVerweigung)
	{
		string text = null;
		checked
		{
			if (arrWires_intPartConUID_K_IdentCon[intPartConUId] > 0)
			{
				string left = arrParts_strAccessScope[(int)arrWires_intPartConUID_K_IdentCon[intPartConUId]];
				if (Operators.CompareString(left, "LocalVariable", TextCompare: false) != 0)
				{
					if (Operators.CompareString(left, "GlobalVariable", TextCompare: false) == 0)
					{
						string text2 = "\"" + arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_K_IdentCon[intPartConUId]] + "\"";
						text = GetAdressAbsolut(arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_Operand[intPartConUId]]);
						text = MnemonikAdresse(text, GUI.bMneInt);
						if (Operators.CompareString(text, "", TextCompare: false) == 0)
						{
							text = text2;
						}
					}
					else
					{
						string text2 = "";
						text = "";
					}
				}
				else
				{
					string text2 = "#" + arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_K_IdentCon[intPartConUId]];
					text = text2;
				}
			}
			else
			{
				string text2 = " ";
			}
			string text3 = "      L     " + text + "; ";
			AwlZielDatei.WriteLine(text3);
			WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
			intLADZeile++;
			string text4 = Conversions.ToString(intLADZeile);
			string text5 = " Zeile " + text4 + " " + text3;
			if (blnDetailausgabe)
			{
				GUI.AddListboxDetail(text5, Clear: false);
			}
			InfoZielDatei.WriteLine(text5);
			intZaehlerGenerieteLabels++;
			string text6 = Conversions.ToString(intZaehlerGenerieteLabels);
			int num = 2 - Strings.Len(text6);
			for (int i = 0; i <= num; i++)
			{
				text6 = "0" + text6;
			}
			text6 = "_" + text6;
			text3 = ((!GUI.bMneInt) ? ("      SPL   " + text6 + "; ") : ("      JL    " + text6 + "; "));
			AwlZielDatei.WriteLine(text3);
			WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
			text4 = Conversions.ToString(intLADZeile);
			text5 = " Zeile " + text4 + " " + text3;
			if (blnDetailausgabe)
			{
				GUI.AddListboxDetail(text5, Clear: false);
			}
			InfoZielDatei.WriteLine(text5);
			string text7 = text6;
			long num2 = arrParts_intPartTemplateValueIntValue[intPartConUId] - 1;
			for (long num3 = 0L; num3 <= num2; num3++)
			{
				text6 = arrParts_strAccessLabelName[(int)arrWires_intPartConUID_Dest_IdentCon[(int)num3]];
				text3 = ((!GUI.bMneInt) ? ("      SPA   " + text6 + "; ") : ("      JU    " + text6 + "; "));
				if (Operators.CompareString(text, "#" + arrstr_KeyWords[11] + "." + arrstr_KeyWords[3], TextCompare: false) == 0)
				{
					arrstrStepNr_Comment[(int)num3, 1] = text6;
				}
				AwlZielDatei.WriteLine(text3);
				WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
				intLADZeile++;
				text4 = Conversions.ToString(intLADZeile);
				text5 = " Zeile " + text4 + " " + text3;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text5, Clear: false);
				}
				InfoZielDatei.WriteLine(text5);
			}
			text3 = text7 + ": NOP   0; ";
			AwlZielDatei.WriteLine(text3);
			WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text3, ref arrstrSKVerweigung);
			intLADZeile++;
			text4 = Conversions.ToString(intLADZeile);
			text5 = " Zeile " + text4 + " " + text3;
			if (blnDetailausgabe)
			{
				GUI.AddListboxDetail(text5, Clear: false);
			}
			InfoZielDatei.WriteLine(text5);
			return Conversions.ToString(Value: true);
		}
	}

	private string WriteAWLVergleicher(ref StreamWriter AwlZielDatei, ref StreamWriter InfoZielDatei, ref StreamWriter ErrorZielDatei, int intPartConUId, string[] arrstr_DBZugriffeFBAbsolut, string[] arrstr_DBZugriffeFBSymb, string[] arrstr_DBZugriffeFBSymbDBName, string[] arrstr_DBZugriffeFBSymbVariableName, ref int intZeigerDBZugriffeFB, string strVergleicher, string strTyp, string strUO, ref string[] arrstr_KeyWords, ref string[,] arrstrFB, ref string[,] arrstrFBInfo, ref string[,] arrstrFBInfoZ, ref long[,] arrlngFBInfo, ref long[,] arrlngFBInfoZ, ref string[,] arrstrSKInfo, ref string[,] arrstrSKInfoZ, ref long[,] arrlngSKInfo, ref long[,] arrlngSKInfoZ, ref string[,] arrstrSKVerweigung)
	{
		string text = null;
		string text2;
		if (Operators.CompareString(strUO, "O", TextCompare: false) != 0)
		{
			text2 = ((!GUI.bMneInt) ? "      U(    ; " : "      A(    ; ");
		}
		else
		{
			text2 = "      O(    ; ";
		}
		AwlZielDatei.WriteLine(text2);
		WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text2, ref arrstrSKVerweigung);
		string text3 = Conversions.ToString(intLADZeile);
		string text4 = " Zeile " + text3 + " " + text2;
		if (blnDetailausgabe)
		{
			GUI.AddListboxDetail(text4, Clear: false);
		}
		InfoZielDatei.WriteLine(text4);
		text = " ";
		checked
		{
			switch (arrParts_strAccessScope[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]])
			{
			case "LiteralConstant":
			{
				string left = arrParts_strAccessConstantFormat[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]];
				text = ((Operators.CompareString(left, "DecSigned", TextCompare: false) != 0) ? arrParts_strAccessConstant[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]] : arrParts_strAccessConstant[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]]);
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					text = "0";
				}
				break;
			}
			case "LocalVariable":
			{
				string text5 = "#" + arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]];
				text = text5;
				break;
			}
			case "GlobalVariable":
			{
				string text5 = ((Operators.CompareString(arrParts_strAccessSymbolNameKennung[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]], "MehrfachGlobal", TextCompare: false) != 0) ? arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]] : arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]]);
				if (Operators.CompareString(arrParts_strAccess_Symbol_Address_Area[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]], "DB", TextCompare: false) == 0)
				{
					string text7;
					string text6;
					unchecked
					{
						text6 = Conversions.ToString(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[checked((int)arrWires_intPartConUID_In1_IdentCon[intPartConUId])]) / 8);
						text7 = Conversions.ToString(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[checked((int)arrWires_intPartConUID_In1_IdentCon[intPartConUId])]) % 8);
					}
					switch (arrParts_strAccess_Symbol_Address_Type[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]])
					{
					case "Bool":
						text6 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text6)) + text6;
						text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]] + ".DBX" + text6 + "." + text7;
						break;
					case "Byte":
					case "Char":
					case "SInt":
					case "USInt":
						text6 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text6)) + text6;
						text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]] + ".DBB" + text6;
						break;
					case "Word":
					case "Int":
					case "UInt":
					case "S5Time":
						text6 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text6)) + text6;
						text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]] + ".DBW" + text6;
						break;
					case "DWord":
					case "DInt":
					case "UDInt":
					case "Real":
					case "Time":
						text6 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text6)) + text6;
						text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]] + ".DBD" + text6;
						break;
					default:
						text = GetAdressAbsolut(arrParts_strAccessSearchSymbolName[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]]);
						break;
					}
					arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = text;
					arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = text5;
					arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrParts_strAccessSymbolName_Anfang[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]];
					arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrParts_strAccessSymbolName_Rest[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]];
					intZeigerDBZugriffeFB++;
					if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
					{
						arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
					}
				}
				else
				{
					text = GetAdressAbsolut(arrParts_strAccessSearchSymbolName[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]]);
				}
				text = MnemonikAdresse(text, GUI.bMneInt);
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					text = text5;
				}
				break;
			}
			case "TypedConstant":
				text = arrParts_strAccessConstant[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]];
				break;
			default:
				text = arrParts_strAccessConstant[(int)arrWires_intPartConUID_In1_IdentCon[intPartConUId]];
				break;
			}
			string text8 = text;
			text2 = "      L     " + text8 + "; ";
			AwlZielDatei.WriteLine(text2);
			WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text2, ref arrstrSKVerweigung);
			intLADZeile++;
			text3 = Conversions.ToString(intLADZeile);
			text4 = " Zeile " + text3 + " " + text2;
			if (blnDetailausgabe)
			{
				GUI.AddListboxDetail(text4, Clear: false);
			}
			InfoZielDatei.WriteLine(text4);
			text = " ";
			switch (arrParts_strAccessScope[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]])
			{
			case "LiteralConstant":
			{
				string left2 = arrParts_strAccessConstantFormat[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]];
				text = ((Operators.CompareString(left2, "DecSigned", TextCompare: false) != 0) ? arrParts_strAccessConstant[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]] : arrParts_strAccessConstant[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]]);
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					text = "0";
				}
				break;
			}
			case "LocalVariable":
			{
				string text5 = "#" + arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]];
				text = text5;
				break;
			}
			case "GlobalVariable":
			{
				string text5 = ((Operators.CompareString(arrParts_strAccessSymbolNameKennung[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]], "MehrfachGlobal", TextCompare: false) != 0) ? arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]] : arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]]);
				if (Operators.CompareString(arrParts_strAccess_Symbol_Address_Area[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]], "DB", TextCompare: false) == 0)
				{
					string text7;
					string text6;
					unchecked
					{
						text6 = Conversions.ToString(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[checked((int)arrWires_intPartConUID_In2_IdentCon[intPartConUId])]) / 8);
						text7 = Conversions.ToString(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[checked((int)arrWires_intPartConUID_In2_IdentCon[intPartConUId])]) % 8);
					}
					switch (arrParts_strAccess_Symbol_Address_Type[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]])
					{
					case "Bool":
						text6 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text6)) + text6;
						text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]] + ".DBX" + text6 + "." + text7;
						break;
					case "Byte":
					case "Char":
					case "SInt":
					case "USInt":
						text6 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text6)) + text6;
						text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]] + ".DBB" + text6;
						break;
					case "Word":
					case "Int":
					case "UInt":
					case "S5Time":
						text6 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text6)) + text6;
						text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]] + ".DBW" + text6;
						break;
					case "DWord":
					case "DInt":
					case "UDInt":
					case "Real":
					case "Time":
						text6 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text6)) + text6;
						text = "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]] + ".DBD" + text6;
						break;
					default:
						text = GetAdressAbsolut(arrParts_strAccessSearchSymbolName[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]]);
						break;
					}
					arrstr_DBZugriffeFBAbsolut[intZeigerDBZugriffeFB] = text;
					arrstr_DBZugriffeFBSymb[intZeigerDBZugriffeFB] = text5;
					arrstr_DBZugriffeFBSymbDBName[intZeigerDBZugriffeFB] = arrParts_strAccessSymbolName_Anfang[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]];
					arrstr_DBZugriffeFBSymbVariableName[intZeigerDBZugriffeFB] = arrParts_strAccessSymbolName_Rest[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]];
					intZeigerDBZugriffeFB++;
					if (intZeigerDBZugriffeFB >= arrstr_DBZugriffeFBSymb.Length)
					{
						arrstr_DBZugriffeFBAbsolut = (string[])Utils.CopyArray(arrstr_DBZugriffeFBAbsolut, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymb = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymb, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbDBName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbDBName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
						arrstr_DBZugriffeFBSymbVariableName = (string[])Utils.CopyArray(arrstr_DBZugriffeFBSymbVariableName, new string[intZeigerDBZugriffeFB + 1000 + 1]);
					}
				}
				else
				{
					text = GetAdressAbsolut(arrParts_strAccessSearchSymbolName[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]]);
				}
				text = MnemonikAdresse(text, GUI.bMneInt);
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					text = text5;
				}
				break;
			}
			case "TypedConstant":
				text = arrParts_strAccessConstant[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]];
				break;
			default:
				text = arrParts_strAccessConstant[(int)arrWires_intPartConUID_In2_IdentCon[intPartConUId]];
				break;
			}
			text8 = text;
			text2 = "      L     " + text8 + "; ";
			AwlZielDatei.WriteLine(text2);
			WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text2, ref arrstrSKVerweigung);
			intLADZeile++;
			text3 = Conversions.ToString(intLADZeile);
			text4 = " Zeile " + text3 + " " + text2;
			if (blnDetailausgabe)
			{
				GUI.AddListboxDetail(text4, Clear: false);
			}
			InfoZielDatei.WriteLine(text4);
			string text9 = "==";
			string text10 = "I";
			switch (strVergleicher)
			{
			case "Gt":
				text9 = ">";
				break;
			case "Ge":
				text9 = ">=";
				break;
			case "Lt":
				text9 = "<";
				break;
			case "Le":
				text9 = "<=";
				break;
			case "Eq":
				text9 = "==";
				break;
			case "Ne":
				text9 = "<>";
				break;
			}
			_ = arrParts_strPartTemplateValueType[intPartConUId];
			_ = arrParts_strPartTemplateValueName[intPartConUId];
			switch (arrParts_strPartTemplateValueTypeValue[intPartConUId])
			{
			case "Int":
				text10 = "I";
				break;
			case "DInt":
				text10 = "D";
				break;
			case "Real":
				text10 = "R";
				break;
			}
			text2 = ((Strings.Len(text9) != 1) ? ("      " + text9 + text10 + "   ; ") : ("      " + text9 + text10 + "    ; "));
			AwlZielDatei.WriteLine(text2);
			WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text2, ref arrstrSKVerweigung);
			intLADZeile++;
			text3 = Conversions.ToString(intLADZeile);
			text4 = " Zeile " + text3 + " " + text2;
			if (blnDetailausgabe)
			{
				GUI.AddListboxDetail(text4, Clear: false);
			}
			InfoZielDatei.WriteLine(text4);
			text2 = "      )     ; ";
			AwlZielDatei.WriteLine(text2);
			WriteStrFB(ref ErrorZielDatei, ref arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, text2, ref arrstrSKVerweigung);
			text3 = Conversions.ToString(intLADZeile);
			text4 = " Zeile " + text3 + " " + text2;
			if (blnDetailausgabe)
			{
				GUI.AddListboxDetail(text4, Clear: false);
			}
			InfoZielDatei.WriteLine(text4);
			return Conversions.ToString(Value: true);
		}
	}

	private bool CheckLoadXMLFile(ref string XMLFile, ref StreamWriter InfoZielDatei)
	{
		XmlDocument xmlDocument = new XmlDocument();
		bool result;
		try
		{
			xmlDocument.Load(XMLFile);
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			string text = "Error: 222, Load XML-File " + XMLFile + " : " + ex2.Message;
			if (blnDetailausgabe)
			{
				GUI.AddListboxDetail(text, Clear: false);
			}
			GUI.AddListBoxStatus(text, Clear: false);
			InfoZielDatei.WriteLine(text);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string FCXML2AWL(ref StreamWriter InfoZielDatei, ref StreamWriter LogZielDatei, ref StreamWriter ErrorZielDatei, string strQuellXML, ref string[] arrstr_QV, ref string[,] arrstrFBInfo, ref string[,] arrstrFBInfoZ, ref long[,] arrlngFBInfo, ref long[,] arrlngFBInfoZ, ref string[] arrstrOperand, ref long[,] arrlngOperandInfo)
	{
		XmlDocument Ourxml = new XmlDocument();
		string text = "";
		string text2 = Conversions.ToString(0);
		blnDetailausgabe = GUI.cbExtOutput.Checked;
		blnStatusausgabe = GUI.cbExtOutput.Checked;
		arrstrLoad = "";
		intSeqNoAnzLocalVariable = 0;
		arrstrSeqNoLocalVariableName = new string[101];
		arrstrSeqNoLocalVariableValue = new string[101];
		intUBoundarrstrSeqNoLocalVariable = Information.UBound(arrstrSeqNoLocalVariableValue);
		intFC975AnzLocalVariable = 0;
		arrstrFC975LocalVariableSeq = new string[101];
		arrstrFC975LocalVariableStep = new string[101];
		arrstrFC975LocalVariableExtSync = new string[101];
		intUBoundarrstrFC975LocalVariable = Information.UBound(arrstrFC975LocalVariableExtSync);
		strFC975LocalVariableSeqAktiv = "";
		strFC975LocalVariableStepAktiv = "";
		strFC975LocalVariableExtSyncAktiv = "";
		blnFC975LocalVariableAssignAktiv = false;
		long num = 1000L;
		string result;
		checked
		{
			try
			{
				Ourxml.Load(strQuellXML);
				num = 1001L;
				XmlNamespaceManager ns = new XmlNamespaceManager(Ourxml.NameTable);
				ns.AddNamespace("ns", "");
				ns.AddNamespace("nsAWL", strAddNamespaceNsAWL);
				ns.AddNamespace("nsKOP", strAddNamespaceNsKOP);
				ns.AddNamespace("nsIF", strAddNamespaceNsIF);
				num = 1002L;
				XmlNode node = Ourxml.DocumentElement.SelectNodes(".//SW.Blocks.FC/AttributeList")[0];
				_ = Ourxml.DocumentElement.SelectNodes(".//SW.Blocks.FC/ObjectList")[0];
				string xMLInfo = GetXMLInfo(ref node, "Number", "", -1);
				num = 1003L;
				intZaehlerGenerieteLabels = 100L;
				text2 = xMLInfo;
				intFBNr = Conversions.ToInteger(xMLInfo);
				XmlNodeList xmlNodeList = Ourxml.DocumentElement.SelectNodes(".//SW.Blocks.FC/ObjectList/SW.Blocks.CompileUnit");
				num = 1104L;
				string text3 = "FC" + text2 + ": Network.Count = " + Conversions.ToString(xmlNodeList.Count);
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text3, Clear: false);
				}
				InfoZielDatei.WriteLine(text3);
				int num2 = xmlNodeList.Count - 1;
				for (int i = 0; i <= num2; i++)
				{
					_ = xmlNodeList.Count - 1;
					num = 11000 * (i + 1);
					if (blnDetailausgabe)
					{
						GUI.AddListBoxStatus("FC" + Conversions.ToString(intFBNr) + ":Convert Network " + Conversions.ToString(i + 1), Clear: false);
					}
					text3 = " ";
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text3, Clear: false);
					}
					InfoZielDatei.WriteLine(text3);
					text3 = " ";
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text3, Clear: false);
					}
					InfoZielDatei.WriteLine(text3);
					XmlNode node2 = xmlNodeList[i];
					string value = node2.Attributes.GetNamedItem("ID").Value;
					int num3 = Convert.ToInt32(value, 16);
					text3 = "i=" + Conversions.ToString(i) + " ID=" + value;
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text3, Clear: false);
					}
					InfoZielDatei.WriteLine(text3);
					text3 = "Network " + Conversions.ToString(num3);
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text3, Clear: false);
					}
					InfoZielDatei.WriteLine(text3);
					XmlNode node3 = node2.SelectSingleNode("ObjectList");
					GetMultilingualNetworkTitle(ref ns, ref node3, "Title");
					string text4 = text2;
					node2.SelectSingleNode("ObjectList");
					string xMLInfo2 = GetXMLInfo(ref node2, "AttributeList/ProgrammingLanguage", "", -1);
					text3 = "ProgrammingLanguage: " + xMLInfo2;
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text3, Clear: false);
					}
					InfoZielDatei.WriteLine(text3);
					XmlNode node4 = node2.SelectSingleNode("AttributeList").SelectSingleNode("NetworkSource");
					if (Operators.CompareString(xMLInfo2, "LAD_CLASSIC", TextCompare: false) != 0)
					{
						text = ((Operators.CompareString(xMLInfo2, "LAD", TextCompare: false) != 0) ? ".//nsAWL" : ".//nsKOP");
					}
					string xMLInfoNS = GetXMLInfoNS(ref ns, ref node4, "", text + ":StatementList", "xmlns", 1);
					string xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node4, "", text + ":FlgNet", "xmlns", 1);
					text3 = "StatementList xmlns = " + xMLInfoNS;
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text3, Clear: false);
					}
					InfoZielDatei.WriteLine(text3);
					text3 = "FlgNet xmlns = " + xMLInfoNS2;
					if (blnDetailausgabe)
					{
						GUI.AddListboxDetail(text3, Clear: false);
					}
					InfoZielDatei.WriteLine(text3);
					text = ((Operators.CompareString(xMLInfoNS, strAddNamespaceNsAWL, TextCompare: false) != 0) ? ".//ns" : ".//nsAWL");
					num = 1005L;
					switch (xMLInfo2)
					{
					case "STL":
						num = (i + 1) * 1000 + 11;
						FC_AwlCode_STL(ref InfoZielDatei, ref Ourxml, ref ns, ref node2, text, ref arrstr_QV, text4);
						num = (i + 1) * 1000 + 12;
						break;
					case "LAD":
						strFehlerTextKOPnichtUebersetzbar = "";
						strOperandLADAux = "L      0.0";
						num = (i + 1) * 1000 + 13;
						xMLInfoNS = text4;
						ReadXML_Network_LAD_CLASSIC(ref InfoZielDatei, ref ErrorZielDatei, ref Ourxml, ref ns, ref node2, ".//nsKOP", ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, "x", ref arrstrOperand, ref arrlngOperandInfo, (int)intFBNr, i + 1, "FC");
						num = (i + 1) * 1000 + 14;
						if (Operators.CompareString(strFehlerTextKOPnichtUebersetzbar, "", TextCompare: false) == 0)
						{
							listAwlLines_LADClassic(ref InfoZielDatei, ref LogZielDatei, ref ErrorZielDatei, (int)intFBNr, i + 1, "FC");
							num = (i + 1) * 1000 + 15;
						}
						Auswertung_Aufrufe_FC975_LADCLASSIC(ref InfoZielDatei, ref arrstr_QV, text4);
						num = (i + 1) * 1000 + 16;
						break;
					}
				}
				num = 1021L;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text3 = "Error: 201," + Conversions.ToString(num) + "," + text2 + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text3, Clear: false);
				}
				GUI.AddListBoxStatus(text3, Clear: false);
				InfoZielDatei.WriteLine(text3);
				result = Conversions.ToString(Value: false);
				ProjectData.ClearProjectError();
				goto IL_06b0;
			}
			result = Conversions.ToString(Value: true);
			goto IL_06b0;
		}
		IL_06b0:
		return result;
	}

	private string FC_AwlCode_STL(ref StreamWriter InfoZielDatei, ref XmlDocument Ourxml, ref XmlNamespaceManager OurNSmgr, ref XmlNode nodeNW, string strNS, ref string[] arrstr_QV, string strFBNrNWNr)
	{
		checked
		{
			int num3 = default;
			string result;
			try
			{
				XmlNodeList xmlNodeList = nodeNW.SelectNodes(strNS + ":StlStatement", OurNSmgr);
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail("AwlStatement.Count = " + Conversions.ToString(xmlNodeList.Count), Clear: false);
				}
				InfoZielDatei.WriteLine("AwlStatement.Count = " + Conversions.ToString(xmlNodeList.Count));
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail("", Clear: false);
				}
				InfoZielDatei.WriteLine(" ");
				string[] array = new string[2];
				string[] array2 = new string[2];
				string[] array3 = new string[2];
				string[] array4 = new string[2];
				string[] array5 = new string[2];
				string[] array6 = new string[2];
				string[] array7 = new string[2];
				string[] array8 = new string[2];
				string[] array9 = new string[2];
				string[] array10 = new string[2];
				string[] array11 = new string[2];
				string[] array12 = new string[2];
				int num = Conversions.ToInteger(strFBNrNWNr);
				bool flag;
				if ((num < 1001) | (num > 1255))
				{
					num = 0;
					flag = false;
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					int num2 = xmlNodeList.Count - 1;
					int j = default;
					int k = default;
					string text4 = default;
					for (int i = 0; i <= num2; i++)
					{
						num3 = 10000 * (j + 1) + i;
						Conversions.ToString(i + 1);
						XmlNode node = xmlNodeList[i];
						XmlNodeList xmlNodeList2 = node.SelectNodes(strNS + ":Access", OurNSmgr);
						XmlNode node2 = xmlNodeList2[0];
						string xMLInfoNS = GetXMLInfoNS(ref OurNSmgr, ref node, "", strNS + ":StlToken", "Text", 1);
						string xMLInfoNS2 = GetXMLInfoNS(ref OurNSmgr, ref node, "", strNS + ":Access", "Scope", 1);
						string xMLInfoNS3 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Constant", strNS + ":ConstantType", "", -1);
						string xMLInfoNS4 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Constant", strNS + ":ConstantValue", "", -1);
						string xMLInfoNS5 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Symbol", strNS + ":Component", "Name", 1);
						string xMLInfoNS6 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Symbol", strNS + ":Address", "Informative", 1);
						string xMLInfoNS7 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Symbol", strNS + ":Address", "BitOffset", 1);
						string xMLInfoNS8 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Symbol", strNS + ":Address", "Type", 1);
						string xMLInfoNS9 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Symbol", strNS + ":Address", "Area", 1);
						string xMLInfoNS10 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":Symbol", strNS + ":Address", "BlockNumber", 1);
						GetXMLInfoNS(ref OurNSmgr, ref node, strNS + ":Access", strNS + ":CallInfo", "Name", 1);
						string xMLInfoNS11 = GetXMLInfoNS(ref OurNSmgr, ref node, strNS + ":Access", strNS + ":CallInfo", "BlockType", 1);
						GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":CallInfo", strNS + ":IntegerAttribute", "Name", 1);
						GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":CallInfo", strNS + ":IntegerAttribute", "Informative", 1);
						string xMLInfoNS12 = GetXMLInfoNS(ref OurNSmgr, ref node2, strNS + ":CallInfo", strNS + ":IntegerAttribute", "Informative", -1);
						if (Operators.CompareString(xMLInfoNS, "CALL", TextCompare: false) == 0)
						{
							k = k;
						}
						string strSymbolScope = "";
						string strSymbol = "";
						string strSymbolAbsolut = "";
						GetSymbol(ref Ourxml, ref OurNSmgr, ref node2, strNS, ref strSymbolScope, ref strSymbol, ref strSymbolAbsolut);
						if ((Operators.CompareString(xMLInfoNS, "L", TextCompare: false) == 0) & (Operators.CompareString(xMLInfoNS2, "LiteralConstant", TextCompare: false) == 0) & (Operators.CompareString(xMLInfoNS3, "Int", TextCompare: false) == 0))
						{
							arrstrLoad = xMLInfoNS4;
						}
						bool flag2;
						if ((Operators.CompareString(xMLInfoNS, "T", TextCompare: false) == 0) & (Operators.CompareString(xMLInfoNS2, "LocalVariable", TextCompare: false) == 0))
						{
							flag2 = false;
							int num4 = intSeqNoAnzLocalVariable;
							for (k = 1; k <= num4; k++)
							{
								if (Operators.CompareString(arrstrSeqNoLocalVariableName[k], xMLInfoNS5, TextCompare: false) == 0)
								{
									arrstrSeqNoLocalVariableValue[k] = arrstrLoad;
									flag2 = true;
									break;
								}
							}
							if (!flag2)
							{
								intSeqNoAnzLocalVariable++;
								if (intSeqNoAnzLocalVariable >= intUBoundarrstrSeqNoLocalVariable)
								{
									ref string[] reference = ref arrstrSeqNoLocalVariableName;
									reference = (string[])Utils.CopyArray(reference, new string[intUBoundarrstrSeqNoLocalVariable + 100 + 1]);
									ref string[] reference2 = ref arrstrSeqNoLocalVariableValue;
									reference2 = (string[])Utils.CopyArray(reference2, new string[intUBoundarrstrSeqNoLocalVariable + 100 + 1]);
									intUBoundarrstrSeqNoLocalVariable = Information.UBound(arrstrSeqNoLocalVariableValue);
								}
								arrstrSeqNoLocalVariableName[intSeqNoAnzLocalVariable] = xMLInfoNS5;
								arrstrSeqNoLocalVariableValue[intSeqNoAnzLocalVariable] = arrstrLoad;
							}
						}
						if ((Operators.CompareString(strFC975LocalVariableExtSyncAktiv, "", TextCompare: false) != 0) & (Operators.CompareString(xMLInfoNS, "Assign", TextCompare: false) != 0))
						{
							strFC975LocalVariableExtSyncAktiv = "";
							strFC975LocalVariableSeqAktiv = "";
							strFC975LocalVariableStepAktiv = "";
						}
						if (blnFC975LocalVariableAssignAktiv & (Operators.CompareString(xMLInfoNS, "Assign", TextCompare: false) != 0))
						{
							blnFC975LocalVariableAssignAktiv = false;
							strFC975LocalVariableExtSyncAktiv = "";
							strFC975LocalVariableSeqAktiv = "";
							strFC975LocalVariableStepAktiv = "";
						}
						if (((Operators.CompareString(xMLInfoNS, "A", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS, "U", TextCompare: false) == 0) | (Operators.CompareString(xMLInfoNS, "O", TextCompare: false) == 0)) && ((Operators.CompareString(xMLInfoNS2, "LocalVariable", TextCompare: false) == 0) & (Operators.CompareString(strSymbolScope, "LocalVariable", TextCompare: false) == 0)))
						{
							int num5 = intFC975AnzLocalVariable;
							for (j = 1; j <= num5; j++)
							{
								if (Operators.CompareString(arrstrFC975LocalVariableExtSync[j], strSymbol, TextCompare: false) == 0)
								{
									strFC975LocalVariableExtSyncAktiv = strSymbol;
									strFC975LocalVariableSeqAktiv = arrstrFC975LocalVariableSeq[j];
									strFC975LocalVariableStepAktiv = arrstrFC975LocalVariableStep[j];
									break;
								}
							}
						}
						if ((Operators.CompareString(xMLInfoNS, "Assign", TextCompare: false) == 0) & (Operators.CompareString(xMLInfoNS2, "GlobalVariable", TextCompare: false) == 0) & (Operators.CompareString(strFC975LocalVariableExtSyncAktiv, "", TextCompare: false) != 0))
						{
							blnFC975LocalVariableAssignAktiv = true;
							int num6 = (int)Math.Round(Conversion.Val(arrstr_QV[0]));
							num6++;
							arrstr_QV[0] = Conversions.ToString(num6);
							if (num6 > Information.UBound(arrstr_QV))
							{
								arrstr_QV = (string[])Utils.CopyArray(arrstr_QV, new string[num6 + 10000 + 1]);
							}
							string text = "";
							if (Operators.CompareString(xMLInfoNS6, "true", TextCompare: false) == 0)
							{
								string text2 = Conversions.ToString(unchecked(Conversions.ToInteger(xMLInfoNS7) / 8));
								text2 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text2)) + text2;
								string text3 = Conversions.ToString(unchecked(Conversions.ToInteger(xMLInfoNS7) % 8));
								if (Operators.CompareString(xMLInfoNS8, "Bool", TextCompare: false) == 0)
								{
									text = xMLInfoNS9 switch
									{
										"Memory" => "M" + text2 + "." + text3, 
										"Output" => (!GUI.bMneInt) ? ("A" + text2 + "." + text3) : ("Q" + text2 + "." + text3), 
										"DB" => "DB" + xMLInfoNS10 + ".DBX" + text2 + "." + text3, 
										_ => "", 
									};
								}
							}
							text4 = strFC975LocalVariableSeqAktiv;
							string text5 = "0";
							string text6 = strFC975LocalVariableStepAktiv;
							arrstr_QV[num6] = text + ";" + text4 + ";SK;" + text5 + ";" + text6;
						}
						if (xmlNodeList2.Count > 0)
						{
							XmlNodeList xmlNodeList3 = node2.SelectNodes(strNS + ":Parameter", OurNSmgr);
							array = new string[xmlNodeList3.Count + 1];
							array2 = new string[xmlNodeList3.Count + 1];
							array3 = new string[xmlNodeList3.Count + 1];
							array4 = new string[xmlNodeList3.Count + 1];
							array5 = new string[xmlNodeList3.Count + 1];
							array6 = new string[xmlNodeList3.Count + 1];
							array7 = new string[xmlNodeList3.Count + 1];
							array8 = new string[xmlNodeList3.Count + 1];
							array9 = new string[xmlNodeList3.Count + 1];
							array10 = new string[xmlNodeList3.Count + 1];
							array11 = new string[xmlNodeList3.Count + 1];
							array12 = new string[xmlNodeList3.Count + 1];
							int num7 = xmlNodeList3.Count - 1;
							for (k = 0; k <= num7; k++)
							{
								XmlNode node3 = xmlNodeList3[k];
								array[k] = "";
								array2[k] = "";
								array3[k] = "";
								int num8 = node3.Attributes.Count - 1;
								for (int l = 0; l <= num8; l++)
								{
									string name = node3.Attributes[l].Name;
									string value = node3.Attributes[l].Value;
									switch (name)
									{
									case "Name":
										array[k] = value;
										break;
									case "Type":
										array2[k] = value;
										break;
									case "Section":
										array3[k] = value;
										break;
									}
								}
								array4[k] = GetXMLInfoNS(ref OurNSmgr, ref node3, "", strNS + ":Access", "Scope", 1);
								array5[k] = GetXMLInfoNS(ref OurNSmgr, ref node3, strNS + ":Constant", strNS + ":ConstantType", "", -1);
								array6[k] = GetXMLInfoNS(ref OurNSmgr, ref node3, strNS + ":Constant", strNS + ":ConstantValue", "", -1);
								array7[k] = GetXMLInfoNS(ref OurNSmgr, ref node3, strNS + ":Symbol", strNS + ":Component", "Name", 1);
								array8[k] = GetXMLInfoNS(ref OurNSmgr, ref node3, strNS + ":Symbol", strNS + ":Address", "Informative", 1);
								array9[k] = GetXMLInfoNS(ref OurNSmgr, ref node3, strNS + ":Symbol", strNS + ":Address", "BitOffset", 1);
								array10[k] = GetXMLInfoNS(ref OurNSmgr, ref node3, strNS + ":Symbol", strNS + ":Address", "Type", 1);
								array11[k] = GetXMLInfoNS(ref OurNSmgr, ref node3, strNS + ":Symbol", strNS + ":Address", "Area", 1);
								array12[k] = GetXMLInfoNS(ref OurNSmgr, ref node3, strNS + ":Symbol", strNS + ":Address", "BlockNumber", 1);
								XmlNode NodeAC = node3.SelectNodes(strNS + ":Access", OurNSmgr)[0];
								strSymbolScope = "";
								strSymbol = "";
								strSymbolAbsolut = "";
								GetSymbol(ref Ourxml, ref OurNSmgr, ref NodeAC, strNS, ref strSymbolScope, ref strSymbol, ref strSymbolAbsolut);
								if ((Operators.CompareString(array4[k], "LocalVariable", TextCompare: false) == 0) & (Operators.CompareString(strSymbolScope, "LocalVariable", TextCompare: false) == 0))
								{
									array7[k] = strSymbol;
								}
							}
						}
						Information.UBound(array);
						if (Information.UBound(array) == 4 && ((Operators.CompareString(xMLInfoNS, "CALL", TextCompare: false) == 0) & (Operators.CompareString(xMLInfoNS2, "Call", TextCompare: false) == 0) & (Operators.CompareString(xMLInfoNS11, "FC", TextCompare: false) == 0) & (Operators.CompareString(xMLInfoNS12, "975", TextCompare: false) == 0) & ((Operators.CompareString(array[0], "Sequence", TextCompare: false) == 0) | (Operators.CompareString(array[0], "sequence", TextCompare: false) == 0)) & (Operators.CompareString(array2[0], "Int", TextCompare: false) == 0) & (Operators.CompareString(array3[0], "Input", TextCompare: false) == 0) & ((Operators.CompareString(array[1], "Step", TextCompare: false) == 0) | (Operators.CompareString(array[1], "step", TextCompare: false) == 0)) & (Operators.CompareString(array2[1], "Int", TextCompare: false) == 0) & (Operators.CompareString(array3[1], "Input", TextCompare: false) == 0) & (Operators.CompareString(array4[1], "LiteralConstant", TextCompare: false) == 0) & (Operators.CompareString(array5[1], "Int", TextCompare: false) == 0) & ((Operators.CompareString(array[2], "Ext_Sync", TextCompare: false) == 0) | (Operators.CompareString(array[2], "extSync", TextCompare: false) == 0)) & (Operators.CompareString(array2[2], "Bool", TextCompare: false) == 0) & (Operators.CompareString(array3[2], "Output", TextCompare: false) == 0)))
						{
							if (Operators.CompareString(array4[2], "GlobalVariable", TextCompare: false) == 0)
							{
								int num6 = (int)Math.Round(Conversion.Val(arrstr_QV[0]));
								num6++;
								arrstr_QV[0] = Conversions.ToString(num6);
								if (num6 > Information.UBound(arrstr_QV))
								{
									arrstr_QV = (string[])Utils.CopyArray(arrstr_QV, new string[num6 + 10000 + 1]);
								}
								string text = "";
								if (Conversions.ToBoolean(array8[2]))
								{
									string text2 = Conversions.ToString(unchecked(Conversions.ToInteger(array9[2]) / 8));
									text2 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text2)) + text2;
									string text3 = Conversions.ToString(unchecked(Conversions.ToInteger(array9[2]) % 8));
									string left = array10[2];
									if (Operators.CompareString(left, "Bool", TextCompare: false) == 0)
									{
										text = array11[2] switch
										{
											"Memory" => "M" + text2 + "." + text3, 
											"Output" => (!GUI.bMneInt) ? ("A" + text2 + "." + text3) : ("Q" + text2 + "." + text3), 
											"DB" => "DB" + array12[2] + ".DBX" + text2 + "." + text3, 
											_ => "", 
										};
									}
								}
								string left2 = array4[0];
								if (Operators.CompareString(left2, "LiteralConstant", TextCompare: false) != 0)
								{
									if (Operators.CompareString(left2, "LocalVariable", TextCompare: false) == 0)
									{
										flag2 = false;
										int num9 = intSeqNoAnzLocalVariable;
										for (k = 1; k <= num9; k++)
										{
											if (Operators.CompareString(arrstrSeqNoLocalVariableName[k], array7[0], TextCompare: false) == 0)
											{
												int num10 = Conversions.ToInteger(arrstrSeqNoLocalVariableValue[k]);
												text4 = ((!((num10 >= 1) & (num10 <= 255))) ? strFBNrNWNr : Conversions.ToString(num10 + 1000));
												flag2 = true;
												break;
											}
										}
										if (!flag2)
										{
											text4 = strFBNrNWNr;
										}
									}
									else
									{
										text4 = strFBNrNWNr;
									}
								}
								else
								{
									text4 = Conversions.ToString((int)Math.Round(Conversions.ToDouble(array6[0]) + 1000.0));
								}
								string text5 = "0";
								string text6 = array6[1];
								_ = array7[2];
								arrstr_QV[num6] = text + ";" + text4 + ";SK;" + text5 + ";" + text6;
							}
							if (Operators.CompareString(array4[2], "LocalVariable", TextCompare: false) == 0)
							{
								flag2 = false;
								int num11 = intFC975AnzLocalVariable;
								for (j = 1; j <= num11; j++)
								{
									if (Operators.CompareString(arrstrFC975LocalVariableExtSync[j], array7[2], TextCompare: false) != 0)
									{
										continue;
									}
									if (Operators.CompareString(array4[0], "LiteralConstant", TextCompare: false) == 0)
									{
										arrstrFC975LocalVariableSeq[j] = Conversions.ToString((int)Math.Round(Conversions.ToDouble(array6[0]) + 1000.0));
									}
									else if (Operators.CompareString(array4[0], "LocalVariable", TextCompare: false) == 0)
									{
										flag2 = false;
										int num12 = intSeqNoAnzLocalVariable;
										for (k = 1; k <= num12; k++)
										{
											if (Operators.CompareString(arrstrSeqNoLocalVariableName[k], array7[0], TextCompare: false) == 0)
											{
												int num10 = Conversions.ToInteger(arrstrSeqNoLocalVariableValue[k]);
												if ((num10 >= 1) & (num10 <= 255))
												{
													arrstrFC975LocalVariableSeq[j] = Conversions.ToString(num10 + 1000);
												}
												else
												{
													arrstrFC975LocalVariableSeq[j] = strFBNrNWNr;
												}
												flag2 = true;
												break;
											}
										}
										if (!flag2)
										{
											arrstrFC975LocalVariableSeq[j] = strFBNrNWNr;
										}
									}
									else
									{
										arrstrFC975LocalVariableSeq[j] = strFBNrNWNr;
									}
									arrstrFC975LocalVariableStep[j] = array6[1];
									flag2 = true;
									break;
								}
								if (!flag2)
								{
									intFC975AnzLocalVariable++;
									if (intFC975AnzLocalVariable >= intUBoundarrstrFC975LocalVariable)
									{
										ref string[] reference3 = ref arrstrFC975LocalVariableSeq;
										reference3 = (string[])Utils.CopyArray(reference3, new string[intUBoundarrstrFC975LocalVariable + 100 + 1]);
										ref string[] reference4 = ref arrstrFC975LocalVariableStep;
										reference4 = (string[])Utils.CopyArray(reference4, new string[intUBoundarrstrFC975LocalVariable + 100 + 1]);
										ref string[] reference5 = ref arrstrFC975LocalVariableExtSync;
										reference5 = (string[])Utils.CopyArray(reference5, new string[intUBoundarrstrFC975LocalVariable + 100 + 1]);
										intUBoundarrstrFC975LocalVariable = Information.UBound(arrstrFC975LocalVariableExtSync);
									}
									arrstrFC975LocalVariableExtSync[intFC975AnzLocalVariable] = array7[2];
									if (Operators.CompareString(array4[0], "LiteralConstant", TextCompare: false) == 0)
									{
										arrstrFC975LocalVariableSeq[intFC975AnzLocalVariable] = Conversions.ToString((int)Math.Round(Conversions.ToDouble(array6[0]) + 1000.0));
									}
									else if (Operators.CompareString(array4[0], "LocalVariable", TextCompare: false) == 0)
									{
										flag2 = false;
										int num13 = intSeqNoAnzLocalVariable;
										for (k = 1; k <= num13; k++)
										{
											if (Operators.CompareString(arrstrSeqNoLocalVariableName[k], array7[0], TextCompare: false) == 0)
											{
												int num10 = Conversions.ToInteger(arrstrSeqNoLocalVariableValue[k]);
												if ((num10 >= 1) & (num10 <= 255))
												{
													arrstrFC975LocalVariableSeq[j] = Conversions.ToString(num10 + 1000);
												}
												else
												{
													arrstrFC975LocalVariableSeq[j] = strFBNrNWNr;
												}
												flag2 = true;
												break;
											}
										}
										if (!flag2)
										{
											arrstrFC975LocalVariableSeq[j] = strFBNrNWNr;
										}
									}
									else
									{
										arrstrFC975LocalVariableSeq[intFC975AnzLocalVariable] = strFBNrNWNr;
									}
									arrstrFC975LocalVariableStep[intFC975AnzLocalVariable] = array6[1];
								}
							}
						}
						Information.UBound(array);
						if (Information.UBound(array) != 4 || !((Operators.CompareString(xMLInfoNS, "CALL", TextCompare: false) == 0) & (Operators.CompareString(xMLInfoNS2, "Call", TextCompare: false) == 0) & (Operators.CompareString(xMLInfoNS11, "FC", TextCompare: false) == 0) & (Operators.CompareString(xMLInfoNS12, "976", TextCompare: false) == 0) & ((Operators.CompareString(array[0], "Sequence", TextCompare: false) == 0) | (Operators.CompareString(array[0], "sequence", TextCompare: false) == 0)) & (Operators.CompareString(array2[0], "Int", TextCompare: false) == 0) & (Operators.CompareString(array3[0], "Input", TextCompare: false) == 0) & ((Operators.CompareString(array[1], "Step", TextCompare: false) == 0) | (Operators.CompareString(array[1], "step", TextCompare: false) == 0)) & (Operators.CompareString(array2[1], "Int", TextCompare: false) == 0) & (Operators.CompareString(array3[1], "Input", TextCompare: false) == 0) & (Operators.CompareString(array4[1], "LiteralConstant", TextCompare: false) == 0) & (Operators.CompareString(array5[1], "Int", TextCompare: false) == 0) & ((Operators.CompareString(array[2], "Ext_Sync", TextCompare: false) == 0) | (Operators.CompareString(array[2], "extSync", TextCompare: false) == 0)) & (Operators.CompareString(array2[2], "Bool", TextCompare: false) == 0) & (Operators.CompareString(array3[2], "Output", TextCompare: false) == 0)))
						{
							continue;
						}
						if (Operators.CompareString(array4[2], "GlobalVariable", TextCompare: false) == 0)
						{
							int num6 = (int)Math.Round(Conversion.Val(arrstr_QV[0]));
							num6++;
							arrstr_QV[0] = Conversions.ToString(num6);
							if (num6 > Information.UBound(arrstr_QV))
							{
								arrstr_QV = (string[])Utils.CopyArray(arrstr_QV, new string[num6 + 10000 + 1]);
							}
							string text = "";
							if (Conversions.ToBoolean(array8[2]))
							{
								string text2 = Conversions.ToString(unchecked(Conversions.ToInteger(array9[2]) / 8));
								text2 = Strings.Mid("                                                                                ", 1, 7 - Strings.Len(text2)) + text2;
								string text3 = Conversions.ToString(unchecked(Conversions.ToInteger(array9[2]) % 8));
								string left3 = array10[2];
								if (Operators.CompareString(left3, "Bool", TextCompare: false) == 0)
								{
									text = array11[2] switch
									{
										"Memory" => "M" + text2 + "." + text3, 
										"Output" => (!GUI.bMneInt) ? ("A" + text2 + "." + text3) : ("Q" + text2 + "." + text3), 
										"DB" => "DB" + array12[2] + ".DBX" + text2 + "." + text3, 
										_ => "", 
									};
								}
							}
							string left4 = array4[0];
							if (Operators.CompareString(left4, "LiteralConstant", TextCompare: false) != 0)
							{
								if (Operators.CompareString(left4, "LocalVariable", TextCompare: false) == 0)
								{
									flag2 = false;
									int num14 = intSeqNoAnzLocalVariable;
									for (k = 1; k <= num14; k++)
									{
										if (Operators.CompareString(arrstrSeqNoLocalVariableName[k], array7[0], TextCompare: false) == 0)
										{
											int num10 = Conversions.ToInteger(arrstrSeqNoLocalVariableValue[k]);
											text4 = ((!((num10 >= 1) & (num10 <= 255))) ? strFBNrNWNr : Conversions.ToString(num10 + 1000));
											flag2 = true;
											break;
										}
									}
									if (!flag2)
									{
										text4 = strFBNrNWNr;
									}
								}
								else
								{
									text4 = strFBNrNWNr;
								}
							}
							else
							{
								text4 = Conversions.ToString((int)Math.Round(Conversions.ToDouble(array6[0]) + 1000.0));
							}
							string text5 = "0";
							string text6 = array6[1];
							_ = array7[2];
							arrstr_QV[num6] = text + ";" + text4 + ";SK;" + text5 + ";" + text6;
						}
						if (Operators.CompareString(array4[2], "LocalVariable", TextCompare: false) != 0)
						{
							continue;
						}
						flag2 = false;
						int num15 = intFC975AnzLocalVariable;
						for (j = 1; j <= num15; j++)
						{
							if (Operators.CompareString(arrstrFC975LocalVariableExtSync[j], array7[2], TextCompare: false) != 0)
							{
								continue;
							}
							if (Operators.CompareString(array4[0], "LiteralConstant", TextCompare: false) == 0)
							{
								arrstrFC975LocalVariableSeq[j] = Conversions.ToString((int)Math.Round(Conversions.ToDouble(array6[0]) + 1000.0));
							}
							else if (Operators.CompareString(array4[0], "LocalVariable", TextCompare: false) == 0)
							{
								flag2 = false;
								int num16 = intSeqNoAnzLocalVariable;
								for (k = 1; k <= num16; k++)
								{
									if (Operators.CompareString(arrstrSeqNoLocalVariableName[k], array7[0], TextCompare: false) == 0)
									{
										int num10 = Conversions.ToInteger(arrstrSeqNoLocalVariableValue[k]);
										if ((num10 >= 1) & (num10 <= 255))
										{
											arrstrFC975LocalVariableSeq[j] = Conversions.ToString(num10 + 1000);
										}
										else
										{
											arrstrFC975LocalVariableSeq[j] = strFBNrNWNr;
										}
										flag2 = true;
										break;
									}
								}
								if (!flag2)
								{
									arrstrFC975LocalVariableSeq[j] = strFBNrNWNr;
								}
							}
							else
							{
								arrstrFC975LocalVariableSeq[j] = strFBNrNWNr;
							}
							arrstrFC975LocalVariableStep[j] = array6[1];
							flag2 = true;
							break;
						}
						if (flag2)
						{
							continue;
						}
						intFC975AnzLocalVariable++;
						if (intFC975AnzLocalVariable >= intUBoundarrstrFC975LocalVariable)
						{
							ref string[] reference6 = ref arrstrFC975LocalVariableSeq;
							reference6 = (string[])Utils.CopyArray(reference6, new string[intUBoundarrstrFC975LocalVariable + 100 + 1]);
							ref string[] reference7 = ref arrstrFC975LocalVariableStep;
							reference7 = (string[])Utils.CopyArray(reference7, new string[intUBoundarrstrFC975LocalVariable + 100 + 1]);
							ref string[] reference8 = ref arrstrFC975LocalVariableExtSync;
							reference8 = (string[])Utils.CopyArray(reference8, new string[intUBoundarrstrFC975LocalVariable + 100 + 1]);
							intUBoundarrstrFC975LocalVariable = Information.UBound(arrstrFC975LocalVariableExtSync);
						}
						arrstrFC975LocalVariableExtSync[j] = array7[2];
						if (Operators.CompareString(array4[0], "LiteralConstant", TextCompare: false) == 0)
						{
							arrstrFC975LocalVariableSeq[j] = Conversions.ToString((int)Math.Round(Conversions.ToDouble(array6[0]) + 1000.0));
						}
						else if (Operators.CompareString(array4[0], "LocalVariable", TextCompare: false) == 0)
						{
							flag2 = false;
							int num17 = intSeqNoAnzLocalVariable;
							for (k = 1; k <= num17; k++)
							{
								if (Operators.CompareString(arrstrSeqNoLocalVariableName[k], array7[0], TextCompare: false) == 0)
								{
									int num10 = Conversions.ToInteger(arrstrSeqNoLocalVariableValue[k]);
									if ((num10 >= 1) & (num10 <= 255))
									{
										arrstrFC975LocalVariableSeq[j] = Conversions.ToString(num10 + 1000);
									}
									else
									{
										arrstrFC975LocalVariableSeq[j] = strFBNrNWNr;
									}
									flag2 = true;
									break;
								}
							}
							if (!flag2)
							{
								arrstrFC975LocalVariableSeq[j] = strFBNrNWNr;
							}
						}
						else
						{
							arrstrFC975LocalVariableSeq[j] = strFBNrNWNr;
						}
						arrstrFC975LocalVariableStep[j] = array6[1];
					}
				}
				result = Conversions.ToString(Value: true);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text7 = "FC_AwlCode_STL Error: 224," + Conversions.ToString(num3) + "," + Conversions.ToString(intFBNr) + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text7, Clear: false);
				}
				GUI.AddListBoxStatus(text7, Clear: false);
				InfoZielDatei.WriteLine(text7);
				result = Conversions.ToString(Value: false);
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private string Auswertung_Aufrufe_FC975_LADCLASSIC(ref StreamWriter InfoZielDatei, ref string[] arrstr_QV, string strFCNrNWNr)
	{
		string text = null;
		string result;
		checked
		{
			try
			{
				text = Conversions.ToString(2000);
				int num = Conversions.ToInteger(strFCNrNWNr);
				if ((num < 1001) | (num > 1255))
				{
					num = 0;
				}
				int num2 = Information.UBound(arrWireAWL);
				string text7 = default;
				for (int i = 1; i <= num2 && arrWireAWL[i] != 0L; i++)
				{
					string left = arrParts_strAccessScope[(int)arrWires_intPartConUID_In_IdentCon[(int)arrWireAWL[i]]];
					string left2 = arrParts_strAccessConstantFormat[(int)arrWires_intPartConUID_In_IdentCon[(int)arrWireAWL[i]]];
					string text2 = arrParts_strAccessConstant[(int)arrWires_intPartConUID_In_IdentCon[(int)arrWireAWL[i]]];
					string left3 = arrParts_strAccessScope[(int)arrWires_intPartConUID_Out1_IdentCon[(int)arrWireAWL[i]]];
					string text3 = arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_Out1_IdentCon[(int)arrWireAWL[i]]];
					if ((Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[i]], "Move", TextCompare: false) == 0) & (Operators.CompareString(left, "LiteralConstant", TextCompare: false) == 0) & (Operators.CompareString(left2, "Int", TextCompare: false) == 0) & (Operators.CompareString(left3, "LocalVariable", TextCompare: false) == 0))
					{
						arrstrLoad = text2;
						bool flag = false;
						int num3 = intSeqNoAnzLocalVariable;
						for (int j = 1; j <= num3; j++)
						{
							if (Operators.CompareString(arrstrSeqNoLocalVariableName[j], text3, TextCompare: false) == 0)
							{
								arrstrSeqNoLocalVariableValue[j] = arrstrLoad;
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							intSeqNoAnzLocalVariable++;
							if (intSeqNoAnzLocalVariable >= intUBoundarrstrSeqNoLocalVariable)
							{
								ref string[] reference = ref arrstrSeqNoLocalVariableName;
								reference = (string[])Utils.CopyArray(reference, new string[intUBoundarrstrSeqNoLocalVariable + 100 + 1]);
								ref string[] reference2 = ref arrstrSeqNoLocalVariableValue;
								reference2 = (string[])Utils.CopyArray(reference2, new string[intUBoundarrstrSeqNoLocalVariable + 100 + 1]);
								intUBoundarrstrSeqNoLocalVariable = Information.UBound(arrstrSeqNoLocalVariableValue);
							}
							arrstrSeqNoLocalVariableName[intSeqNoAnzLocalVariable] = text3;
							arrstrSeqNoLocalVariableValue[intSeqNoAnzLocalVariable] = arrstrLoad;
						}
					}
					if ((Operators.CompareString(strFC975LocalVariableExtSyncAktiv, "", TextCompare: false) != 0) & (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[i]], "Coil", TextCompare: false) != 0))
					{
						strFC975LocalVariableExtSyncAktiv = "";
						strFC975LocalVariableSeqAktiv = "";
						strFC975LocalVariableStepAktiv = "";
					}
					if (blnFC975LocalVariableAssignAktiv & (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[i]], "Coil", TextCompare: false) != 0))
					{
						blnFC975LocalVariableAssignAktiv = false;
						strFC975LocalVariableExtSyncAktiv = "";
						strFC975LocalVariableSeqAktiv = "";
						strFC975LocalVariableStepAktiv = "";
					}
					if (Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[i]], "Contact", TextCompare: false) == 0 && Operators.CompareString(arrParts_strAccessScope[(int)arrWires_intPartConUID_Operand[(int)arrWireAWL[i]]], "LocalVariable", TextCompare: false) == 0)
					{
						int num4 = intFC975AnzLocalVariable;
						for (int k = 1; k <= num4; k++)
						{
							if (Operators.CompareString(arrstrFC975LocalVariableExtSync[k], arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_Operand[(int)arrWireAWL[i]]], TextCompare: false) == 0)
							{
								strFC975LocalVariableExtSyncAktiv = arrParts_strAccessSymbolName[(int)arrWires_intPartConUID_Operand[(int)arrWireAWL[i]]];
								strFC975LocalVariableSeqAktiv = arrstrFC975LocalVariableSeq[k];
								strFC975LocalVariableStepAktiv = arrstrFC975LocalVariableStep[k];
								break;
							}
						}
					}
					if ((Operators.CompareString(arrParts_strPartGate[(int)arrWireAWL[i]], "Coil", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strAccessScope[(int)arrWires_intPartConUID_Operand[(int)arrWireAWL[i]]], "GlobalVariable", TextCompare: false) == 0) & (Operators.CompareString(strFC975LocalVariableExtSyncAktiv, "", TextCompare: false) != 0))
					{
						blnFC975LocalVariableAssignAktiv = true;
						int num5 = (int)Math.Round(Conversion.Val(arrstr_QV[0]));
						num5++;
						arrstr_QV[0] = Conversions.ToString(num5);
						if (num5 > Information.UBound(arrstr_QV))
						{
							arrstr_QV = (string[])Utils.CopyArray(arrstr_QV, new string[num5 + 10000 + 1]);
						}
						string text4 = "";
						if (Operators.CompareString(arrParts_strAccess_Symbol_Address_Informative[(int)arrWires_intPartConUID_Operand[(int)arrWireAWL[i]]], "true", TextCompare: false) == 0)
						{
							string text5;
							string text6;
							unchecked
							{
								text5 = Conversions.ToString(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[checked((int)arrWires_intPartConUID_Operand[(int)arrWireAWL[i]])]) / 8);
								text5 = Strings.Mid("                                                                                ", 1, checked(5 - Strings.Len(text5))) + text5;
								text6 = Conversions.ToString(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[checked((int)arrWires_intPartConUID_Operand[(int)arrWireAWL[i]])]) % 8);
							}
							string left4 = arrParts_strAccess_Symbol_Address_Type[(int)arrWires_intPartConUID_Operand[(int)arrWireAWL[i]]];
							if (Operators.CompareString(left4, "Bool", TextCompare: false) == 0)
							{
								text4 = arrParts_strAccess_Symbol_Address_Area[(int)arrWires_intPartConUID_Operand[(int)arrWireAWL[i]]] switch
								{
									"Memory" => "M" + text5 + "." + text6, 
									"Output" => (!GUI.bMneInt) ? ("A" + text5 + "." + text6) : ("Q" + text5 + "." + text6), 
									"DB" => "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[(int)arrWires_intPartConUID_Operand[(int)arrWireAWL[i]]] + ".DBX" + text5 + "." + text6, 
									_ => "", 
								};
							}
						}
						text7 = strFC975LocalVariableSeqAktiv;
						string text8 = "0";
						string text9 = strFC975LocalVariableStepAktiv;
						arrstr_QV[num5] = text4 + ";" + text7 + ";SK;" + text8 + ";" + text9;
					}
					text = Conversions.ToString(2010);
					if ((Operators.CompareString(arrParts_strCall_CallInfo_Name[(int)arrWireAWL[i]], "SK_CHECK_STEP_FC", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strCall_CallInfo_Name[(int)arrWireAWL[i]], "SkCheckStep_FC", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strCall_CallInfo_Name[(int)arrWireAWL[i]], "SeqCheckStep_FC", TextCompare: false) == 0))
					{
						int num6 = (int)Math.Round(Conversions.ToDouble(arrWires_strNameCon_Name[(int)arrWireAWL[i], 0]) - 2.0);
						for (int l = 1; l <= num6; l++)
						{
							if (!((Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l], "Sequence", TextCompare: false) == 0) | (Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l], "sequence", TextCompare: false) == 0)) || !(((Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l], "Sequence", TextCompare: false) == 0) | (Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l], "sequence", TextCompare: false) == 0)) & ((Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l + 1], "Step", TextCompare: false) == 0) | (Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l + 1], "step", TextCompare: false) == 0)) & ((Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l + 2], "Ext_Sync", TextCompare: false) == 0) | (Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l + 2], "extSync", TextCompare: false) == 0))))
							{
								continue;
							}
							int num7 = Conversions.ToInteger(arrWires_strIdentCon_UID[(int)arrWireAWL[i], l]);
							int num8 = Conversions.ToInteger(arrWires_strIdentCon_UID[(int)arrWireAWL[i], l + 1]);
							int num9 = Conversions.ToInteger(arrWires_strIdentCon_UID[(int)arrWireAWL[i], l + 2]);
							bool flag;
							if ((Operators.CompareString(arrParts_strAccessConstantFormat[num8], "Int", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strAccessScope[num8], "LiteralConstant", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strAccessConstantFormat[num8], "Int", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strAccessScope[num9], "GlobalVariable", TextCompare: false) == 0))
							{
								int num5 = (int)Math.Round(Conversion.Val(arrstr_QV[0]));
								num5++;
								arrstr_QV[0] = Conversions.ToString(num5);
								if (num5 > Information.UBound(arrstr_QV))
								{
									arrstr_QV = (string[])Utils.CopyArray(arrstr_QV, new string[num5 + 10000 + 1]);
								}
								string text4 = "";
								if (Conversions.ToBoolean(arrParts_strAccess_Symbol_Address_Informative[num9]))
								{
									string text5 = Conversions.ToString(unchecked(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[num9]) / 8));
									text5 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text5)) + text5;
									string text6 = Conversions.ToString(unchecked(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[num9]) % 8));
									string left5 = arrParts_strAccess_Symbol_Address_Type[num9];
									if (Operators.CompareString(left5, "Bool", TextCompare: false) == 0)
									{
										text4 = arrParts_strAccess_Symbol_Address_Area[num9] switch
										{
											"Memory" => "M" + text5 + "." + text6, 
											"Output" => (!GUI.bMneInt) ? ("A" + text5 + "." + text6) : ("Q" + text5 + "." + text6), 
											"DB" => "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[num9] + ".DBX" + text5 + "." + text6, 
											_ => "", 
										};
									}
								}
								string left6 = arrParts_strAccessScope[num7];
								if (Operators.CompareString(left6, "LiteralConstant", TextCompare: false) != 0)
								{
									if (Operators.CompareString(left6, "LocalVariable", TextCompare: false) == 0)
									{
										flag = false;
										int num10 = intSeqNoAnzLocalVariable;
										for (int j = 1; j <= num10; j++)
										{
											if (Operators.CompareString(arrstrSeqNoLocalVariableName[j], arrParts_strAccessSymbolName[num7], TextCompare: false) == 0)
											{
												int num11 = Conversions.ToInteger(arrstrSeqNoLocalVariableValue[j]);
												text7 = ((!((num11 >= 1) & (num11 <= 255))) ? Conversions.ToString(num) : Conversions.ToString(num11 + 1000));
												flag = true;
												break;
											}
										}
										if (!flag)
										{
											text7 = Conversions.ToString(num);
										}
									}
									else
									{
										text7 = Conversions.ToString(num);
									}
								}
								else
								{
									text7 = Conversions.ToString(Conversions.ToInteger(arrParts_strAccessConstant[num7]) + 1000);
								}
								string text8 = "0";
								string text9 = arrParts_strAccessConstant[num8];
								_ = arrParts_strAccessSymbolName[num9];
								arrstr_QV[num5] = text4 + ";" + text7 + ";SK;" + text8 + ";" + text9;
							}
							if (!((Operators.CompareString(arrParts_strAccessConstantFormat[num8], "Int", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strAccessScope[num8], "LiteralConstant", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strAccessConstantFormat[num8], "Int", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strAccessScope[num9], "LocalVariable", TextCompare: false) == 0)) || Operators.CompareString(arrParts_strAccessScope[num9], "LocalVariable", TextCompare: false) != 0)
							{
								continue;
							}
							flag = false;
							int num12 = intFC975AnzLocalVariable;
							for (int j = 1; j <= num12; j++)
							{
								if (Operators.CompareString(arrstrFC975LocalVariableExtSync[j], arrParts_strAccessSymbolName[num9], TextCompare: false) != 0)
								{
									continue;
								}
								if (Operators.CompareString(arrParts_strAccessScope[num7], "LiteralConstant", TextCompare: false) == 0)
								{
									arrstrFC975LocalVariableSeq[j] = Conversions.ToString(Conversions.ToInteger(arrParts_strAccessConstant[num7]) + 1000);
								}
								else if (Operators.CompareString(arrParts_strAccessScope[num7], "LocalVariable", TextCompare: false) == 0)
								{
									flag = false;
									int num13 = intSeqNoAnzLocalVariable;
									for (int m = 1; m <= num13; m++)
									{
										if (Operators.CompareString(arrstrSeqNoLocalVariableName[m], arrParts_strAccessSymbolName[num7], TextCompare: false) == 0)
										{
											int num11 = Conversions.ToInteger(arrstrSeqNoLocalVariableValue[m]);
											if ((num11 >= 1) & (num11 <= 255))
											{
												arrstrFC975LocalVariableSeq[j] = Conversions.ToString(num11 + 1000);
											}
											else
											{
												arrstrFC975LocalVariableSeq[j] = Conversions.ToString(num);
											}
											flag = true;
											break;
										}
									}
									if (!flag)
									{
										arrstrFC975LocalVariableSeq[j] = Conversions.ToString(num);
									}
								}
								else
								{
									arrstrFC975LocalVariableSeq[j] = Conversions.ToString(num);
								}
								arrstrFC975LocalVariableStep[j] = arrParts_strAccessConstant[num8];
								flag = true;
								break;
							}
							if (flag)
							{
								continue;
							}
							intFC975AnzLocalVariable++;
							if (intFC975AnzLocalVariable >= intUBoundarrstrFC975LocalVariable)
							{
								ref string[] reference3 = ref arrstrFC975LocalVariableSeq;
								reference3 = (string[])Utils.CopyArray(reference3, new string[intUBoundarrstrFC975LocalVariable + 100 + 1]);
								ref string[] reference4 = ref arrstrFC975LocalVariableStep;
								reference4 = (string[])Utils.CopyArray(reference4, new string[intUBoundarrstrFC975LocalVariable + 100 + 1]);
								ref string[] reference5 = ref arrstrFC975LocalVariableExtSync;
								reference5 = (string[])Utils.CopyArray(reference5, new string[intUBoundarrstrFC975LocalVariable + 100 + 1]);
								intUBoundarrstrFC975LocalVariable = Information.UBound(arrstrFC975LocalVariableExtSync);
							}
							arrstrFC975LocalVariableExtSync[intFC975AnzLocalVariable] = arrParts_strAccessSymbolName[num9];
							if (Operators.CompareString(arrParts_strAccessScope[num7], "LiteralConstant", TextCompare: false) == 0)
							{
								arrstrFC975LocalVariableSeq[intFC975AnzLocalVariable] = Conversions.ToString(Conversions.ToInteger(arrParts_strAccessConstant[num7]) + 1000);
							}
							else if (Operators.CompareString(arrParts_strAccessScope[num7], "LocalVariable", TextCompare: false) == 0)
							{
								flag = false;
								int num14 = intSeqNoAnzLocalVariable;
								for (int m = 1; m <= num14; m++)
								{
									if (Operators.CompareString(arrstrSeqNoLocalVariableName[m], arrParts_strAccessSymbolName[num7], TextCompare: false) == 0)
									{
										int num11 = Conversions.ToInteger(arrstrSeqNoLocalVariableValue[m]);
										if ((num11 >= 1) & (num11 <= 255))
										{
											arrstrFC975LocalVariableSeq[intFC975AnzLocalVariable] = Conversions.ToString(num11 + 1000);
										}
										else
										{
											arrstrFC975LocalVariableSeq[intFC975AnzLocalVariable] = Conversions.ToString(num);
										}
										flag = true;
										break;
									}
								}
								if (!flag)
								{
									arrstrFC975LocalVariableSeq[intFC975AnzLocalVariable] = Conversions.ToString(num);
								}
							}
							else
							{
								arrstrFC975LocalVariableSeq[intFC975AnzLocalVariable] = Conversions.ToString(num);
							}
							arrstrFC975LocalVariableStep[intFC975AnzLocalVariable] = arrParts_strAccessConstant[num8];
						}
					}
					if (!((Operators.CompareString(arrParts_strCall_CallInfo_Name[(int)arrWireAWL[i]], "CHECK_ILOCK_FC", TextCompare: false) == 0) | (Operators.CompareString(arrParts_strCall_CallInfo_Name[(int)arrWireAWL[i]], "CheckIlock_FC", TextCompare: false) == 0)))
					{
						continue;
					}
					text = Conversions.ToString(2020);
					int num15 = (int)Math.Round(Conversions.ToDouble(arrWires_strNameCon_Name[(int)arrWireAWL[i], 0]) - 2.0);
					for (int l = 1; l <= num15; l++)
					{
						if (!((Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l], "Sequence", TextCompare: false) == 0) | (Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l], "sequence", TextCompare: false) == 0)) || !(((Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l], "Sequence", TextCompare: false) == 0) | (Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l], "sequence", TextCompare: false) == 0)) & ((Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l + 1], "Step", TextCompare: false) == 0) | (Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l + 1], "step", TextCompare: false) == 0)) & ((Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l + 2], "Ext_Sync", TextCompare: false) == 0) | (Operators.CompareString(arrWires_strNameCon_Name[(int)arrWireAWL[i], l + 2], "extSync", TextCompare: false) == 0))))
						{
							continue;
						}
						int num7 = Conversions.ToInteger(arrWires_strIdentCon_UID[(int)arrWireAWL[i], l]);
						int num8 = Conversions.ToInteger(arrWires_strIdentCon_UID[(int)arrWireAWL[i], l + 1]);
						int num9 = Conversions.ToInteger(arrWires_strIdentCon_UID[(int)arrWireAWL[i], l + 2]);
						bool flag;
						if ((Operators.CompareString(arrParts_strAccessConstantFormat[num8], "Int", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strAccessScope[num8], "LiteralConstant", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strAccessConstantFormat[num8], "Int", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strAccessScope[num9], "GlobalVariable", TextCompare: false) == 0))
						{
							int num5 = (int)Math.Round(Conversion.Val(arrstr_QV[0]));
							num5++;
							arrstr_QV[0] = Conversions.ToString(num5);
							if (num5 > Information.UBound(arrstr_QV))
							{
								arrstr_QV = (string[])Utils.CopyArray(arrstr_QV, new string[num5 + 10000 + 1]);
							}
							string text4 = "";
							if (Conversions.ToBoolean(arrParts_strAccess_Symbol_Address_Informative[num9]))
							{
								string text5 = Conversions.ToString(unchecked(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[num9]) / 8));
								text5 = Strings.Mid("                                                                                ", 1, 5 - Strings.Len(text5)) + text5;
								string text6 = Conversions.ToString(unchecked(Conversions.ToInteger(arrParts_strAccess_Symbol_Address_BitOffset[num9]) % 8));
								string left7 = arrParts_strAccess_Symbol_Address_Type[num9];
								if (Operators.CompareString(left7, "Bool", TextCompare: false) == 0)
								{
									text4 = arrParts_strAccess_Symbol_Address_Area[num9] switch
									{
										"Memory" => "M" + text5 + "." + text6, 
										"Output" => (!GUI.bMneInt) ? ("A" + text5 + "." + text6) : ("Q" + text5 + "." + text6), 
										"DB" => "DB" + arrParts_strAccess_Symbol_Address_BlockNumber[num9] + ".DBX" + text5 + "." + text6, 
										_ => "", 
									};
								}
							}
							string left8 = arrParts_strAccessScope[num7];
							if (Operators.CompareString(left8, "LiteralConstant", TextCompare: false) != 0)
							{
								if (Operators.CompareString(left8, "LocalVariable", TextCompare: false) == 0)
								{
									flag = false;
									int num16 = intSeqNoAnzLocalVariable;
									for (int j = 1; j <= num16; j++)
									{
										if (Operators.CompareString(arrstrSeqNoLocalVariableName[j], arrParts_strAccessSymbolName[num7], TextCompare: false) == 0)
										{
											int num11 = Conversions.ToInteger(arrstrSeqNoLocalVariableValue[j]);
											text7 = ((!((num11 >= 1) & (num11 <= 255))) ? Conversions.ToString(num) : Conversions.ToString(num11 + 1000));
											flag = true;
											break;
										}
									}
									if (!flag)
									{
										text7 = Conversions.ToString(num);
									}
								}
								else
								{
									text7 = Conversions.ToString(num);
								}
							}
							else
							{
								text7 = Conversions.ToString(Conversions.ToInteger(arrParts_strAccessConstant[num7]) + 1000);
							}
							string text8 = "0";
							string text9 = arrParts_strAccessConstant[num8];
							_ = arrParts_strAccessSymbolName[num9];
							arrstr_QV[num5] = text4 + ";" + text7 + ";SK;" + text8 + ";" + text9;
						}
						if (!((Operators.CompareString(arrParts_strAccessConstantFormat[num8], "Int", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strAccessScope[num8], "LiteralConstant", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strAccessConstantFormat[num8], "Int", TextCompare: false) == 0) & (Operators.CompareString(arrParts_strAccessScope[num9], "LocalVariable", TextCompare: false) == 0)) || Operators.CompareString(arrParts_strAccessScope[num9], "LocalVariable", TextCompare: false) != 0)
						{
							continue;
						}
						flag = false;
						int num17 = intFC975AnzLocalVariable;
						for (int j = 1; j <= num17; j++)
						{
							if (Operators.CompareString(arrstrFC975LocalVariableExtSync[j], arrParts_strAccessSymbolName[num9], TextCompare: false) != 0)
							{
								continue;
							}
							if (Operators.CompareString(arrParts_strAccessScope[num7], "LiteralConstant", TextCompare: false) == 0)
							{
								arrstrFC975LocalVariableSeq[j] = Conversions.ToString(Conversions.ToInteger(arrParts_strAccessConstant[num7]) + 1000);
							}
							else if (Operators.CompareString(arrParts_strAccessScope[num7], "LocalVariable", TextCompare: false) == 0)
							{
								flag = false;
								int num18 = intSeqNoAnzLocalVariable;
								for (int m = 1; m <= num18; m++)
								{
									if (Operators.CompareString(arrstrSeqNoLocalVariableName[m], arrParts_strAccessSymbolName[num7], TextCompare: false) == 0)
									{
										int num11 = Conversions.ToInteger(arrstrSeqNoLocalVariableValue[m]);
										if ((num11 >= 1) & (num11 <= 255))
										{
											arrstrFC975LocalVariableSeq[j] = Conversions.ToString(num11 + 1000);
										}
										else
										{
											arrstrFC975LocalVariableSeq[j] = Conversions.ToString(num);
										}
										flag = true;
										break;
									}
								}
								if (!flag)
								{
									arrstrFC975LocalVariableSeq[j] = Conversions.ToString(num);
								}
							}
							else
							{
								arrstrFC975LocalVariableSeq[j] = Conversions.ToString(num);
							}
							arrstrFC975LocalVariableStep[j] = arrParts_strAccessConstant[num8];
							flag = true;
							break;
						}
						if (flag)
						{
							continue;
						}
						intFC975AnzLocalVariable++;
						if (intFC975AnzLocalVariable >= intUBoundarrstrFC975LocalVariable)
						{
							ref string[] reference6 = ref arrstrFC975LocalVariableSeq;
							reference6 = (string[])Utils.CopyArray(reference6, new string[intUBoundarrstrFC975LocalVariable + 100 + 1]);
							ref string[] reference7 = ref arrstrFC975LocalVariableStep;
							reference7 = (string[])Utils.CopyArray(reference7, new string[intUBoundarrstrFC975LocalVariable + 100 + 1]);
							ref string[] reference8 = ref arrstrFC975LocalVariableExtSync;
							reference8 = (string[])Utils.CopyArray(reference8, new string[intUBoundarrstrFC975LocalVariable + 100 + 1]);
							intUBoundarrstrFC975LocalVariable = Information.UBound(arrstrFC975LocalVariableExtSync);
						}
						arrstrFC975LocalVariableExtSync[intFC975AnzLocalVariable] = arrParts_strAccessSymbolName[num9];
						if (Operators.CompareString(arrParts_strAccessScope[num7], "LiteralConstant", TextCompare: false) == 0)
						{
							arrstrFC975LocalVariableSeq[intFC975AnzLocalVariable] = Conversions.ToString(Conversions.ToInteger(arrParts_strAccessConstant[num7]) + 1000);
						}
						else if (Operators.CompareString(arrParts_strAccessScope[num7], "LocalVariable", TextCompare: false) == 0)
						{
							flag = false;
							int num19 = intSeqNoAnzLocalVariable;
							for (int m = 1; m <= num19; m++)
							{
								if (Operators.CompareString(arrstrSeqNoLocalVariableName[m], arrParts_strAccessSymbolName[num7], TextCompare: false) == 0)
								{
									int num11 = Conversions.ToInteger(arrstrSeqNoLocalVariableValue[m]);
									if ((num11 >= 1) & (num11 <= 255))
									{
										arrstrFC975LocalVariableSeq[intFC975AnzLocalVariable] = Conversions.ToString(num11 + 1000);
									}
									else
									{
										arrstrFC975LocalVariableSeq[intFC975AnzLocalVariable] = Conversions.ToString(num);
									}
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								arrstrFC975LocalVariableSeq[intFC975AnzLocalVariable] = Conversions.ToString(num);
							}
						}
						else
						{
							arrstrFC975LocalVariableSeq[intFC975AnzLocalVariable] = Conversions.ToString(num);
						}
						arrstrFC975LocalVariableStep[intFC975AnzLocalVariable] = arrParts_strAccessConstant[num8];
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text10 = "Auswertung_Aufrufe_FC975_LADCLASSIC Error: 223," + text + "," + Conversions.ToString(intFBNr) + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text10, Clear: false);
				}
				GUI.AddListBoxStatus(text10, Clear: false);
				InfoZielDatei.WriteLine(text10);
				result = Conversions.ToString(Value: false);
				ProjectData.ClearProjectError();
				goto IL_1964;
			}
			result = Conversions.ToString(Value: true);
			goto IL_1964;
		}
		IL_1964:
		return result;
	}

	public string DB979XML2AWL(StreamWriter AwlZielDatei, ref StreamWriter InfoZielDatei, string strQuellXML, ref string[] arg_arrstr_KeyWords)
	{
		XmlDocument xmlDocument = new XmlDocument();
		Conversions.ToString(DateAndTime.Now);
		blnDetailausgabe = GUI.cbExtOutput.Checked;
		blnStatusausgabe = GUI.cbExtOutput.Checked;
		long num = 0L;
		string result;
		checked
		{
			try
			{
				xmlDocument.Load(strQuellXML);
				num = 1L;
				XmlNamespaceManager ns = new XmlNamespaceManager(xmlDocument.NameTable);
				ns.AddNamespace("ns", "");
				ns.AddNamespace("nsAWL", strAddNamespaceNsAWL);
				ns.AddNamespace("nsKOP", strAddNamespaceNsKOP);
				ns.AddNamespace("nsIF", strAddNamespaceNsIF);
				num = 2L;
				XmlNode xmlNode = xmlDocument.DocumentElement.SelectNodes(".//SW.Blocks.GlobalDB/AttributeList")[0];
				string text = ".//nsIF";
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("Interface", ns)[0].SelectNodes(text + ":Sections", ns);
				_ = xmlNodeList.Count;
				XmlNode node = xmlNodeList[0];
				XmlNodeList xmlNodeList2 = node.SelectNodes(text + ":Section", ns);
				_ = xmlNodeList2.Count;
				int num2 = xmlNodeList2.Count - 1;
				string text2;
				for (int i = 0; i <= num2; i++)
				{
					XmlNode node2 = xmlNodeList2[i];
					if (Operators.CompareString(GetXMLInfoNS(ref ns, ref node, "", text + ":Section", "Name", i + 1), "Static", TextCompare: false) != 0)
					{
						continue;
					}
					int num3 = Conversions.ToInteger(GetXMLInfoNS(ref ns, ref node2, "", text + ":Member", "", 0));
					node2.SelectNodes(text + ":Section", ns);
					int num4 = num3;
					for (int j = 1; j <= num4; j++)
					{
						_ = node2.SelectNodes(text + ":Member", ns)[j - 1];
						string xMLInfoNS = GetXMLInfoNS(ref ns, ref node2, "", text + ":Member", "Name", j);
						string xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node2, "", text + ":Member", "Datatype", j);
						if ((Operators.CompareString(xMLInfoNS, "IN", TextCompare: false) == 0) & (Operators.CompareString(xMLInfoNS2, "Array[0..259] of Byte", TextCompare: false) == 0))
						{
							text2 = "DB979ArrayGroesse 260";
							arg_arrstr_KeyWords[25] = text2;
							AwlZielDatei.WriteLine(text2);
							if (blnDetailausgabe)
							{
								GUI.AddListboxDetail(text2, Clear: false);
							}
							InfoZielDatei.WriteLine(text2);
						}
						if ((Operators.CompareString(xMLInfoNS, "IN", TextCompare: false) == 0) & (Operators.CompareString(xMLInfoNS2, "Array[0..1359] of Byte", TextCompare: false) == 0))
						{
							text2 = "DB979ArrayGroesse 1360";
							arg_arrstr_KeyWords[25] = text2;
							AwlZielDatei.WriteLine(text2);
							if (blnDetailausgabe)
							{
								GUI.AddListboxDetail(text2, Clear: false);
							}
							InfoZielDatei.WriteLine(text2);
						}
					}
				}
				num = 22L;
				text2 = " ";
				AwlZielDatei.WriteLine(text2);
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text2, Clear: false);
				}
				InfoZielDatei.WriteLine(text2);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text3 = "Error: 262," + Conversions.ToString(num) + "," + Conversions.ToString(intFBNr) + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text3, Clear: false);
				}
				GUI.AddListBoxStatus(text3, Clear: false);
				InfoZielDatei.WriteLine(text3);
				result = Conversions.ToString(Value: false);
				ProjectData.ClearProjectError();
				goto IL_0399;
			}
			result = Conversions.ToString(Value: true);
			goto IL_0399;
		}
		IL_0399:
		return result;
	}

	public string DB992XML2AWL(StreamWriter AwlZielDatei, ref StreamWriter InfoZielDatei, string strQuellXML, ref string[] arg_arrstr_KeyWords)
	{
		XmlDocument xmlDocument = new XmlDocument();
		Conversions.ToString(DateAndTime.Now);
		blnDetailausgabe = GUI.cbExtOutput.Checked;
		blnStatusausgabe = GUI.cbExtOutput.Checked;
		long num = 0L;
		string result;
		checked
		{
			try
			{
				xmlDocument.Load(strQuellXML);
				num = 1L;
				XmlNamespaceManager ns = new XmlNamespaceManager(xmlDocument.NameTable);
				ns.AddNamespace("ns", "");
				ns.AddNamespace("nsAWL", strAddNamespaceNsAWL);
				ns.AddNamespace("nsKOP", strAddNamespaceNsKOP);
				ns.AddNamespace("nsIF", strAddNamespaceNsIF);
				num = 2L;
				XmlNode xmlNode = xmlDocument.DocumentElement.SelectNodes(".//SW.Blocks.GlobalDB/AttributeList")[0];
				string text = ".//nsIF";
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("Interface", ns)[0].SelectNodes(text + ":Sections", ns);
				_ = xmlNodeList.Count;
				XmlNode node = xmlNodeList[0];
				XmlNodeList xmlNodeList2 = node.SelectNodes(text + ":Section", ns);
				_ = xmlNodeList2.Count;
				int num2 = xmlNodeList2.Count - 1;
				string text2;
				for (int i = 0; i <= num2; i++)
				{
					XmlNode node2 = xmlNodeList2[i];
					if (Operators.CompareString(GetXMLInfoNS(ref ns, ref node, "", text + ":Section", "Name", i + 1), "Static", TextCompare: false) != 0)
					{
						continue;
					}
					int num3 = Conversions.ToInteger(GetXMLInfoNS(ref ns, ref node2, "", text + ":Member", "", 0));
					node2.SelectNodes(text + ":Section", ns);
					int num4 = num3;
					for (int j = 1; j <= num4; j++)
					{
						_ = node2.SelectNodes(text + ":Member", ns)[j - 1];
						string xMLInfoNS = GetXMLInfoNS(ref ns, ref node2, "", text + ":Member", "Name", j);
						string xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node2, "", text + ":Member", "Datatype", j);
						if ((j == 29) & (Operators.CompareString(xMLInfoNS2, "Bool", TextCompare: false) == 0))
						{
							text2 = "DB992.DBX6.7: " + xMLInfoNS;
							arg_arrstr_KeyWords[27] = text2;
							AwlZielDatei.WriteLine(text2);
							if (blnDetailausgabe)
							{
								GUI.AddListboxDetail(text2, Clear: false);
							}
							InfoZielDatei.WriteLine(text2);
						}
					}
				}
				num = 22L;
				text2 = " ";
				AwlZielDatei.WriteLine(text2);
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text2, Clear: false);
				}
				InfoZielDatei.WriteLine(text2);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text3 = "Error: 262," + Conversions.ToString(num) + "," + Conversions.ToString(intFBNr) + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text3, Clear: false);
				}
				GUI.AddListBoxStatus(text3, Clear: false);
				InfoZielDatei.WriteLine(text3);
				result = Conversions.ToString(Value: false);
				ProjectData.ClearProjectError();
				goto IL_0342;
			}
			result = Conversions.ToString(Value: true);
			goto IL_0342;
		}
		IL_0342:
		return result;
	}

	public string DB995XML2AWL(StreamWriter AwlZielDatei, ref StreamWriter InfoZielDatei, string strQuellXML, ref string[] arg_arrstr_KeyWords)
	{
		XmlDocument xmlDocument = new XmlDocument();
		Conversions.ToString(DateAndTime.Now);
		blnDetailausgabe = GUI.cbExtOutput.Checked;
		blnStatusausgabe = GUI.cbExtOutput.Checked;
		long num = 0L;
		string result;
		checked
		{
			try
			{
				xmlDocument.Load(strQuellXML);
				num = 1L;
				XmlNamespaceManager ns = new XmlNamespaceManager(xmlDocument.NameTable);
				ns.AddNamespace("ns", "");
				ns.AddNamespace("nsAWL", strAddNamespaceNsAWL);
				ns.AddNamespace("nsKOP", strAddNamespaceNsKOP);
				ns.AddNamespace("nsIF", strAddNamespaceNsIF);
				num = 2L;
				XmlNode xmlNode = xmlDocument.DocumentElement.SelectNodes(".//SW.Blocks.GlobalDB/AttributeList")[0];
				string text = ".//nsIF";
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("Interface", ns)[0].SelectNodes(text + ":Sections", ns);
				_ = xmlNodeList.Count;
				XmlNode node = xmlNodeList[0];
				XmlNodeList xmlNodeList2 = node.SelectNodes(text + ":Section", ns);
				_ = xmlNodeList2.Count;
				int num2 = xmlNodeList2.Count - 1;
				string text3;
				for (int i = 0; i <= num2; i++)
				{
					XmlNode node2 = xmlNodeList2[i];
					if (Operators.CompareString(GetXMLInfoNS(ref ns, ref node, "", text + ":Section", "Name", i + 1), "Static", TextCompare: false) != 0)
					{
						continue;
					}
					int num3 = Conversions.ToInteger(GetXMLInfoNS(ref ns, ref node2, "", text + ":Member", "", 0));
					node2.SelectNodes(text + ":Section", ns);
					int num4 = num3;
					for (int j = 1; j <= num4; j++)
					{
						_ = node2.SelectNodes(text + ":Member", ns)[j - 1];
						string xMLInfoNS = GetXMLInfoNS(ref ns, ref node2, "", text + ":Member", "Name", j);
						string xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node2, "", text + ":Member", "Datatype", j);
						if (!((Operators.CompareString(xMLInfoNS, "SK_Analyse", TextCompare: false) == 0) & (Strings.Len(xMLInfoNS2) > 20) & (Strings.InStr(xMLInfoNS2, "Array[0..") > 0)))
						{
							continue;
						}
						string text2 = "";
						int num5 = Strings.Len(xMLInfoNS2);
						for (int k = 10; k <= num5; k++)
						{
							string left = Strings.Mid(xMLInfoNS2, k, 1);
							if (Operators.CompareString(left, Conversions.ToString(0), TextCompare: false) < 0 || Operators.CompareString(left, Conversions.ToString(9), TextCompare: false) > 0)
							{
								break;
							}
							text2 += Strings.Mid(xMLInfoNS2, k, 1);
						}
						text3 = "DB995ArrayGroesse " + text2;
						arg_arrstr_KeyWords[28] = text3 + " (" + xMLInfoNS + " , " + xMLInfoNS2 + ")";
						AwlZielDatei.WriteLine(text3);
						if (blnDetailausgabe)
						{
							GUI.AddListboxDetail(text3, Clear: false);
						}
						InfoZielDatei.WriteLine(text3);
					}
				}
				num = 22L;
				text3 = " ";
				AwlZielDatei.WriteLine(text3);
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text3, Clear: false);
				}
				InfoZielDatei.WriteLine(text3);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text4 = "Error: 262," + Conversions.ToString(num) + "," + Conversions.ToString(intFBNr) + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text4, Clear: false);
				}
				GUI.AddListBoxStatus(text4, Clear: false);
				InfoZielDatei.WriteLine(text4);
				result = Conversions.ToString(Value: false);
				ProjectData.ClearProjectError();
				goto IL_03ef;
			}
			result = Conversions.ToString(Value: true);
			goto IL_03ef;
		}
		IL_03ef:
		return result;
	}

	public string DB996XML2AWL(StreamWriter AwlZielDatei, ref StreamWriter InfoZielDatei, string strQuellXML, ref string[] arg_arrstr_KeyWords)
	{
		XmlDocument xmlDocument = new XmlDocument();
		Conversions.ToString(DateAndTime.Now);
		blnDetailausgabe = GUI.cbExtOutput.Checked;
		blnStatusausgabe = GUI.cbExtOutput.Checked;
		long num = 0L;
		string result;
		checked
		{
			try
			{
				xmlDocument.Load(strQuellXML);
				num = 1L;
				XmlNamespaceManager ns = new XmlNamespaceManager(xmlDocument.NameTable);
				ns.AddNamespace("ns", "");
				ns.AddNamespace("nsAWL", strAddNamespaceNsAWL);
				ns.AddNamespace("nsKOP", strAddNamespaceNsKOP);
				ns.AddNamespace("nsIF", strAddNamespaceNsIF);
				num = 2L;
				XmlNode xmlNode = xmlDocument.DocumentElement.SelectNodes(".//SW.Blocks.GlobalDB/AttributeList")[0];
				string text = ".//nsIF";
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("Interface", ns)[0].SelectNodes(text + ":Sections", ns);
				_ = xmlNodeList.Count;
				XmlNode node = xmlNodeList[0];
				XmlNodeList xmlNodeList2 = node.SelectNodes(text + ":Section", ns);
				_ = xmlNodeList2.Count;
				int num2 = xmlNodeList2.Count - 1;
				string text3;
				for (int i = 0; i <= num2; i++)
				{
					XmlNode node2 = xmlNodeList2[i];
					if (Operators.CompareString(GetXMLInfoNS(ref ns, ref node, "", text + ":Section", "Name", i + 1), "Static", TextCompare: false) != 0)
					{
						continue;
					}
					int num3 = Conversions.ToInteger(GetXMLInfoNS(ref ns, ref node2, "", text + ":Member", "", 0));
					node2.SelectNodes(text + ":Section", ns);
					int num4 = num3;
					for (int j = 1; j <= num4; j++)
					{
						_ = node2.SelectNodes(text + ":Member", ns)[j - 1];
						string xMLInfoNS = GetXMLInfoNS(ref ns, ref node2, "", text + ":Member", "Name", j);
						string xMLInfoNS2 = GetXMLInfoNS(ref ns, ref node2, "", text + ":Member", "Datatype", j);
						if (!((Operators.CompareString(xMLInfoNS, "SK_Analyse", TextCompare: false) == 0) & (Strings.Len(xMLInfoNS2) > 20) & (Strings.InStr(xMLInfoNS2, "Array[0..") > 0)))
						{
							continue;
						}
						string text2 = "";
						int num5 = Strings.Len(xMLInfoNS2);
						for (int k = 10; k <= num5; k++)
						{
							string left = Strings.Mid(xMLInfoNS2, k, 1);
							if (Operators.CompareString(left, Conversions.ToString(0), TextCompare: false) < 0 || Operators.CompareString(left, Conversions.ToString(9), TextCompare: false) > 0)
							{
								break;
							}
							text2 += Strings.Mid(xMLInfoNS2, k, 1);
						}
						text3 = "DB996ArrayGroesse " + text2;
						arg_arrstr_KeyWords[29] = text3 + " (" + xMLInfoNS + " , " + xMLInfoNS2 + ")";
						AwlZielDatei.WriteLine(text3);
						if (blnDetailausgabe)
						{
							GUI.AddListboxDetail(text3, Clear: false);
						}
						InfoZielDatei.WriteLine(text3);
					}
				}
				num = 22L;
				text3 = " ";
				AwlZielDatei.WriteLine(text3);
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text3, Clear: false);
				}
				InfoZielDatei.WriteLine(text3);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text4 = "Error: 262," + Conversions.ToString(num) + "," + Conversions.ToString(intFBNr) + ": " + ex2.Message;
				if (blnDetailausgabe)
				{
					GUI.AddListboxDetail(text4, Clear: false);
				}
				GUI.AddListBoxStatus(text4, Clear: false);
				InfoZielDatei.WriteLine(text4);
				result = Conversions.ToString(Value: false);
				ProjectData.ClearProjectError();
				goto IL_03ef;
			}
			result = Conversions.ToString(Value: true);
			goto IL_03ef;
		}
		IL_03ef:
		return result;
	}
}
