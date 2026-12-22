using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Entities.Migrations;

/// <inheritdoc />
public partial class _20261222145558_ExpandCountrySeedData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "CountryName",
            table: "Countries",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldNullable: true);

        migrationBuilder.InsertData(
            table: "Countries",
            columns: new[] { "CountryID", "CountryName" },
            values: new object[,]
            {
                { new Guid("014c0ff1-749e-4ac6-a0fc-e98234c7027a"), "Serbia" },
                { new Guid("0151a452-26af-4738-bad6-3ae795202e72"), "Venezuela" },
                { new Guid("01eb81ff-8a2a-4c4b-89a8-f09731c0a331"), "Puerto Rico" },
                { new Guid("024bf634-43a6-4e1e-9fd4-30a370dbeae3"), "Paraguay" },
                { new Guid("02ca7386-3933-4ca4-8182-fed0844cfb98"), "North Macedonia" },
                { new Guid("03b9bf26-a046-4ded-a7fc-5eb71cd38a0c"), "Austria" },
                { new Guid("040094b2-9cf2-4ed3-b80b-495537385756"), "Åland Islands" },
                { new Guid("06b64d2a-4604-4449-a058-96e9a74a7730"), "Tonga" },
                { new Guid("0811c6d1-5127-46f8-812f-3e8305f512e8"), "Guadeloupe" },
                { new Guid("0870901c-aa63-428a-8df5-a1501ffc0f64"), "Saint Barthélemy" },
                { new Guid("0964a45a-7999-49aa-b77a-c91219fe58d1"), "San Marino" },
                { new Guid("09eb9844-01fa-40a9-898a-2550c21cb5ed"), "United Arab Emirates" },
                { new Guid("0b09fd69-e78c-4c1f-ab12-9f384f5ccc4c"), "Romania" },
                { new Guid("0b4f30c3-859a-4c0e-9ebc-357eb331c26b"), "Saint Martin (French part)" },
                { new Guid("0b544cf3-29f5-424d-a8d3-af4260d91676"), "Afghanistan" },
                { new Guid("0cdd7aa3-a719-4e3e-bcaf-7c81794f9b97"), "Jersey" },
                { new Guid("1014c690-e374-48c8-8867-7416b882233d"), "Syria" },
                { new Guid("113d1974-d4a2-488a-8b3e-eaea41da2e5a"), "Sierra Leone" },
                { new Guid("12178c9b-a6a8-45cb-979d-d1d6f2f663b5"), "Switzerland" },
                { new Guid("12ef9a50-cd1d-4f4c-9bb0-e4072fa7fa6c"), "Saudi Arabia" },
                { new Guid("133aba9a-dbbf-4a41-9197-1fef8d8bfdf4"), "New Zealand" },
                { new Guid("142a43db-4a0e-4648-a529-e0e04f3c1775"), "Liechtenstein" },
                { new Guid("15cb524f-b2f2-4c4b-a692-335ded995969"), "Togo" },
                { new Guid("18a1d1ce-af31-43fb-b505-294e0747d6e4"), "Georgia" },
                { new Guid("1b22c378-0358-4e43-9674-4be0322aed36"), "Svalbard and Jan Mayen" },
                { new Guid("1c03ce74-05d4-4477-b233-548892dfc199"), "Heard Island and McDonald Islands" },
                { new Guid("1cbafe29-16af-43ee-a92a-8d8e5028f8eb"), "Tunisia" },
                { new Guid("1cdf3607-8d77-4f3c-aa2e-36000c448e56"), "Dominican Republic" },
                { new Guid("1de07372-8b66-4f33-8bde-ec5536f9a4db"), "Saint Kitts and Nevis" },
                { new Guid("1e48dc78-6159-49ab-ad63-7f728615d60a"), "Ghana" },
                { new Guid("1e7ce6c3-1e1f-4b6c-9805-38c4a3612e9f"), "Belgium" },
                { new Guid("1f85a095-ad46-44b1-b021-ec48890f5338"), "British Indian Ocean Territory" },
                { new Guid("2076c25d-d138-40fc-b097-0866f7d7d7d0"), "Tajikistan" },
                { new Guid("20c4a425-e83f-47cf-b512-35bd248aba16"), "Oman" },
                { new Guid("2438064b-ede8-4f76-b94b-0c40a779b17a"), "Zambia" },
                { new Guid("24817fef-c483-46ab-b0ad-d5fc9e363523"), "India" },
                { new Guid("253999b9-dbae-4a99-892b-5c51fc1e307b"), "Papua New Guinea" },
                { new Guid("25b8a81f-2eda-4baf-8ca6-a478e1f95953"), "South Georgia and the South Sandwich Islands" },
                { new Guid("2670665e-9fb4-4510-a954-7b5dc90d2e3e"), "Germany" },
                { new Guid("2827ecb6-5a77-4efe-be45-4aa7ff44d323"), "Malawi" },
                { new Guid("2c2d8dba-60c6-42ca-b638-b63cee99684b"), "Qatar" },
                { new Guid("2ea23c8e-f8db-46fa-b6a0-5b0cdbad089c"), "Tuvalu" },
                { new Guid("309207ef-773d-498d-9731-35496aacee26"), "Marshall Islands" },
                { new Guid("31360617-66cf-47aa-81b8-6803981baba5"), "Guinea" },
                { new Guid("31af75d2-9ffe-4af3-b513-42587bc737c2"), "Réunion" },
                { new Guid("3256ab4a-e6b5-410a-a7dc-5c7ee2a06a4f"), "Myanmar" },
                { new Guid("345e1c15-1749-4120-8e14-4ba91068903d"), "Ireland" },
                { new Guid("372680cc-b5fb-419e-8105-9fbc63f82f0b"), "Haiti" },
                { new Guid("3a1f1c35-cc05-427c-81e9-37340c0edaf1"), "Palau" },
                { new Guid("3c6b5dc4-4292-467f-9eb4-2ad58b46db91"), "Vietnam" },
                { new Guid("3cd4a661-5d42-4b9b-9772-6d78ad0f0392"), "Slovenia" },
                { new Guid("3d011a53-818b-4d64-bd6a-dc9053cbf780"), "Egypt" },
                { new Guid("3e5c225d-f557-421f-a9c9-692739774ca0"), "Ethiopia" },
                { new Guid("406d8dda-9a35-47e4-a8f5-c3db5cac31b1"), "Rwanda" },
                { new Guid("41180074-cef3-4506-b6b7-25f8ee61dab3"), "French Guiana" },
                { new Guid("4207b075-41c5-4fb6-8d38-e8fd0c0c7a39"), "Antarctica" },
                { new Guid("42b4ec74-92df-45d2-bd44-1fcb3dd00747"), "Argentina" },
                { new Guid("4324223e-bffe-4597-a02b-206ea2346e5b"), "Zimbabwe" },
                { new Guid("466e3bea-c793-4247-b7e8-6e40a426ff40"), "Cuba" },
                { new Guid("47ae34fa-7783-46d4-beb5-e747e030499e"), "Iraq" },
                { new Guid("49428438-a01e-4640-ac46-153ce43b2777"), "Mayotte" },
                { new Guid("49c8ef12-f9e3-40f9-9da3-d8307938fbab"), "Saint Lucia" },
                { new Guid("4c8a82fb-b50c-4731-8c87-fd030494979f"), "Montserrat" },
                { new Guid("4dea4bc6-038d-4f85-b602-35f1a4ddd04f"), "Antigua and Barbuda" },
                { new Guid("4ed0a492-98de-4f5b-b5c7-1ac49ced1895"), "Djibouti" },
                { new Guid("4ee54804-e133-4246-9b6a-0ea84653e350"), "Tanzania" },
                { new Guid("4f66f2b4-7fd3-4038-a75f-54946aa45f64"), "Republic of the Congo" },
                { new Guid("4f75ed15-ea8f-4175-a8f6-121cfb1d22ab"), "Eswatini" },
                { new Guid("50a60be6-c778-4770-a7a7-f43c46b3851e"), "Bolivia" },
                { new Guid("51ce8d1b-15ef-44b0-92f6-047b0661779b"), "Hungary" },
                { new Guid("527977b0-9656-4e6f-8965-405f0d25b6b8"), "Central African Republic" },
                { new Guid("54ec58d6-d89e-46ed-b7df-55bf4c45d027"), "Northern Mariana Islands" },
                { new Guid("558569e7-4ce2-46c5-b6a6-f775c146bb57"), "Niger" },
                { new Guid("5b0464a9-80da-48f8-82e7-c51077bf8cf7"), "Lebanon" },
                { new Guid("5d29eec4-8b9f-4491-9640-addff00611e4"), "Chad" },
                { new Guid("5d7954e0-fdbb-4d74-8047-bd4c316521ef"), "Portugal" },
                { new Guid("5e066898-0311-4ec3-ae92-53864c361c0b"), "Slovakia" },
                { new Guid("5e85f92a-ae9e-4820-a8ef-3932772120d1"), "Guinea-Bissau" },
                { new Guid("600e98f7-84eb-4a81-982e-31ad1ed8dcdf"), "United Kingdom" },
                { new Guid("60cbf484-34cc-4b0a-8d22-4be987b52073"), "American Samoa" },
                { new Guid("62c6ced9-06e5-4012-bc5b-dd9a6225bdb4"), "Maldives" },
                { new Guid("63588133-5cc4-4c85-be66-01b490dd732e"), "El Salvador" },
                { new Guid("64e644f2-46a3-4e46-91ca-46eff871aeef"), "Luxembourg" },
                { new Guid("65ae086a-1530-4da8-a513-a0145ad7d9c4"), "USA" },
                { new Guid("65c89f75-5f0c-4f37-b6c3-6815db434d24"), "Laos" },
                { new Guid("664507be-5e71-4847-a267-d6ce98894ad5"), "Isle of Man" },
                { new Guid("67bf940e-d039-4efb-bb7d-6954c595e959"), "Gambia" },
                { new Guid("68f683a6-7704-4c7e-bf98-d422f400fda8"), "Singapore" },
                { new Guid("6910589d-143b-4dbd-90cf-b0d51e9961cf"), "Morocco" },
                { new Guid("693fd0d5-8462-4a7c-b2cb-1e4254b1e4e2"), "Mexico" },
                { new Guid("69b573b5-316d-490c-8708-b982e5564a1a"), "Montenegro" },
                { new Guid("69f1ae2f-834d-46fe-a067-a7ee8cee69f5"), "Botswana" },
                { new Guid("6a52a99b-e79a-41d7-8244-054f78ad1bb4"), "Vanuatu" },
                { new Guid("6ad2ffea-1db8-4258-9253-f5d5a89ccc2d"), "Macao" },
                { new Guid("6ad5120b-fb80-4fe2-b13f-885a0d860e0a"), "Azerbaijan" },
                { new Guid("6ae67ee1-8a29-4b2e-94b9-ba31db170fe9"), "Christmas Island" },
                { new Guid("6b56d1da-d0c9-4cb0-adc5-3b7844899b0b"), "Bhutan" },
                { new Guid("6ce789d1-5ba2-4fbb-bf28-cd269f1f9227"), "Democratic Republic of the Congo" },
                { new Guid("6de3d5d5-b555-4ede-81f6-1f18a9c30876"), "Namibia" },
                { new Guid("6e033275-5992-4127-bf83-e935619747b9"), "Turkmenistan" },
                { new Guid("6ec49020-37fb-4eda-8e2d-e372ccc7f844"), "Jordan" },
                { new Guid("6f5c2463-8ea7-4224-844b-c3e3da3d96e4"), "Nepal" },
                { new Guid("70354540-f118-48ea-83cd-4f2dff48da1a"), "New Caledonia" },
                { new Guid("70fd3c54-cb78-419d-a49c-15ad2818c38c"), "Latvia" },
                { new Guid("724cef03-d5b4-4710-b5da-3a4cd0400ecd"), "Cyprus" },
                { new Guid("728383e0-927e-4f99-b00b-d13fce6ecf2e"), "Lesotho" },
                { new Guid("74f2e195-7d54-4528-ba53-f6dd2b4c9596"), "French Polynesia" },
                { new Guid("7646608b-1a49-4a19-81fd-52fb597b6ec1"), "Faroe Islands" },
                { new Guid("78f0f117-dd60-4996-8435-87b20f57aead"), "French Southern Territories" },
                { new Guid("792c254d-36a5-4844-9c66-e4e151191451"), "Czechia" },
                { new Guid("7e146d28-3504-4992-a1ba-a7b565da7abf"), "North Korea" },
                { new Guid("7f80c951-e4d1-4693-a559-51eda0107e31"), "Canada" },
                { new Guid("860b2bea-c8fa-415f-8562-687d29f2f9e0"), "Croatia" },
                { new Guid("86530fa0-785c-433a-a582-f79e37689fb2"), "Dominica" },
                { new Guid("86b3b7f4-6884-434f-b9bc-e84e8f8c9147"), "Uganda" },
                { new Guid("87035350-6495-4a5e-871a-c45f99e21f29"), "Denmark" },
                { new Guid("88c85897-d723-4ad7-a710-e695358607b6"), "Andorra" },
                { new Guid("88e4c939-5ba9-409d-867d-9fe5563093ca"), "Uruguay" },
                { new Guid("89b446a8-c811-4c07-8b62-3409041266c0"), "Guatemala" },
                { new Guid("89b58eff-17cf-4945-9332-28bfbcb1eb3a"), "Gabon" },
                { new Guid("89f4dc87-0436-424c-96c0-4670d3c9d112"), "Equatorial Guinea" },
                { new Guid("8a60b08e-f63d-4c53-886b-4fcc67bc2b47"), "Norfolk Island" },
                { new Guid("8ac115d9-05e8-4816-8f77-02b8c35b7902"), "Senegal" },
                { new Guid("8b36b042-fab5-4108-b56d-bcddd1572f64"), "Falkland Islands (Malvinas)" },
                { new Guid("8cb7cb31-07f3-4a83-af30-2b5cb1db6695"), "Chile" },
                { new Guid("8d4cc2ab-4aac-486c-aaf0-cc1ce5a13c1e"), "Pitcairn" },
                { new Guid("90882398-8579-4c16-917e-16ceac9ad942"), "Netherlands" },
                { new Guid("92957162-d7a4-49ac-89ef-36ada01433da"), "South Sudan" },
                { new Guid("93a0e858-0c86-46d4-a242-8cb8c63c215f"), "Monaco" },
                { new Guid("9431a7e5-62f5-4327-b4fa-7359bee48933"), "Belize" },
                { new Guid("9495e34b-1c2c-47c2-b3c9-4464fb5407a3"), "Madagascar" },
                { new Guid("94d22503-4a6b-4aa5-8796-e56720b2c90b"), "Costa Rica" },
                { new Guid("94e1656e-cf06-456b-8987-78514fb0e7f0"), "Kenya" },
                { new Guid("95df46d4-5af4-4350-92fd-8681db164a57"), "Sweden" },
                { new Guid("960338cc-a3cb-4bed-88a4-470b5376e299"), "France" },
                { new Guid("9653a7f3-1e82-4088-ae81-060121a9a521"), "Poland" },
                { new Guid("97bd6e92-6c9e-4cf4-ae90-7ea152b0303e"), "Bahrain" },
                { new Guid("986a214d-3471-45b6-bfb2-4606ec734a11"), "Guyana" },
                { new Guid("98d9d653-280d-48ac-b439-893ff7fce743"), "Türkiye" },
                { new Guid("9aa8d3a8-54a5-494b-acaf-bc4f68285b71"), "Finland" },
                { new Guid("9b74485f-eaed-4f43-a759-4ee97f5d4bd9"), "Somalia" },
                { new Guid("9c070a47-dd51-44ff-97fc-44f4d15f6a04"), "Bouvet Island" },
                { new Guid("9c28ec3d-df7d-4c0d-92dc-f80b8c6665d0"), "Ukraine" },
                { new Guid("9d31551c-66d4-42ab-87ac-71f9946ab6fd"), "Kosovo" },
                { new Guid("9db6fbe1-c212-4a0d-a1b2-a7316107cce2"), "Sudan" },
                { new Guid("9eb2f692-5c62-406e-8182-e8b0538d0342"), "Comoros" },
                { new Guid("9f116b68-d2da-4dbf-9664-45ca22b41c82"), "Uzbekistan" },
                { new Guid("9f8577cf-9014-47d3-afd4-2f515ab30150"), "Saint Vincent and the Grenadines" },
                { new Guid("9fb0d26d-a2fb-4039-8920-1ba21d9e70fc"), "Peru" },
                { new Guid("a0fa328b-5e89-4f87-a992-11766ceecf1a"), "Martinique" },
                { new Guid("a1e2eb2b-43b4-41c7-9600-7cbdd169297a"), "Saint Pierre and Miquelon" },
                { new Guid("a238ec04-9996-4ac3-ad25-b750f0c9f45a"), "U.S. Virgin Islands" },
                { new Guid("a5b4b9a0-2a2c-4f01-8b25-69d66b946ce2"), "Malaysia" },
                { new Guid("a6d17b3b-e76f-4d23-a222-17f3b82f609b"), "Cook Islands" },
                { new Guid("a71410a7-6d51-4e79-9001-1da2e12846c9"), "Fiji" },
                { new Guid("a83a7361-6b8d-4bad-a270-14c0a85d9e0c"), "Mauritania" },
                { new Guid("a9b1be5d-768d-4ba1-88e7-f3c34e10dcdc"), "Trinidad and Tobago" },
                { new Guid("aa845649-3e2a-4607-aab9-49cd24368e78"), "Kazakhstan" },
                { new Guid("ab3287d3-673a-4ec5-9c96-0570612046f2"), "Kiribati" },
                { new Guid("ac3b02e0-77cf-49be-a8b9-2cde9c431477"), "Norway" },
                { new Guid("acbaf0f2-8558-42f8-8525-7b2e0ec41158"), "Micronesia" },
                { new Guid("aced0d1c-fb09-40db-b944-e5cce4385696"), "Bangladesh" },
                { new Guid("ad45dd54-2b0c-49a6-b0a8-904afe05eeb5"), "Sri Lanka" },
                { new Guid("ae0f96e0-ce22-44d8-a09d-10a656848b4c"), "Colombia" },
                { new Guid("af832d1d-7524-4dbf-8c66-b185a3d02201"), "Hong Kong" },
                { new Guid("af952b43-81f1-404d-8167-a5a18f95d189"), "Cocos (Keeling) Islands" },
                { new Guid("af993fd8-8662-4ba3-9dff-fe65ebb43bc5"), "Grenada" },
                { new Guid("b0da4708-9541-4dcd-b4b1-2d21a8ad2602"), "Japan" },
                { new Guid("b1a48f98-4939-42ad-b1ef-b926139d1e59"), "Mauritius" },
                { new Guid("b2141507-9d74-47c7-924c-76ba1bb122fd"), "Cambodia" },
                { new Guid("b4c32c85-d088-4df2-81c2-eb701d0479f0"), "Kyrgyzstan" },
                { new Guid("b7cb8db6-1a5e-4d11-b447-810a62026914"), "Angola" },
                { new Guid("b841cb4d-0908-46d2-a9c9-4bae6a905460"), "Moldova" },
                { new Guid("b891be8e-791b-4946-b1a9-202a3354e22f"), "Aruba" },
                { new Guid("b8a103d6-665f-45d1-b87f-f5b0b74cab1d"), "Spain" },
                { new Guid("bc3bd320-b46a-40fa-97dd-1473cb1f734c"), "Jamaica" },
                { new Guid("bc3e9ddc-47f4-4ad0-9a06-7bb7152332e3"), "Honduras" },
                { new Guid("bdb93c5b-923e-4beb-b75f-4d25c11fc3f3"), "Brunei" },
                { new Guid("bdf07169-87df-41ab-97a3-55e16153c53d"), "Benin" },
                { new Guid("be81a19e-4b8d-45a0-93b3-8e5a3e373ecb"), "Timor-Leste" },
                { new Guid("bec70bbc-e5c7-42a0-ac57-e0d6aea39a28"), "United States Minor Outlying Islands" },
                { new Guid("c021c6fb-8f89-42d2-9f34-77aae5604a54"), "Nauru" },
                { new Guid("c067f8cb-1bd8-455d-b1ed-2064e8fc9e54"), "Libya" },
                { new Guid("c13e6afc-e82f-4287-917f-0e9b9469aa4b"), "Cabo Verde" },
                { new Guid("c147906b-c0fe-405a-89cc-0f35706e32b9"), "Iceland" },
                { new Guid("c1f6d653-9c0a-4cc2-b7d2-a5943abd3228"), "Malta" },
                { new Guid("c248f5d7-1239-49a0-af2c-13a730f18670"), "Wallis and Futuna" },
                { new Guid("c2581f0a-957f-48a5-bd9b-0e9feab79199"), "Nicaragua" },
                { new Guid("c31bcce1-b9f5-4b20-87e8-055e668683b1"), "Sint Maarten (Dutch part)" },
                { new Guid("c368a654-e16b-4a73-86e5-b6594622f5ee"), "Lithuania" },
                { new Guid("c4d52d66-7232-4a14-b96c-5318ea3b7956"), "Solomon Islands" },
                { new Guid("c5283f48-c756-4ae2-ac83-68a0e67244ec"), "Brazil" },
                { new Guid("c749841f-ba76-48aa-b0b5-2ee241b763dc"), "Greenland" },
                { new Guid("c85ce710-5f20-481f-b5da-81964c065b70"), "Western Sahara" },
                { new Guid("c882aa6f-13fe-4861-bbc8-651ca5f500a5"), "Bahamas" },
                { new Guid("c9ba7567-af01-4777-bbe6-1396215d1ab3"), "Bermuda" },
                { new Guid("c9ea3c0c-e6ab-412f-b760-069a2d0dc0f9"), "Kuwait" },
                { new Guid("ca08585e-a694-46fd-99ec-169db31cd1dd"), "Suriname" },
                { new Guid("ca9d74dc-17cc-4c66-9ed6-cf3b1dd9f7fa"), "Taiwan" },
                { new Guid("cd7d59b6-0210-4ab5-a220-56aa667cc855"), "Pakistan" },
                { new Guid("ce113d38-b1e9-4406-b30b-075d2fcc90ae"), "Italy" },
                { new Guid("cf82f714-f9f4-4bd8-b83d-16425de43016"), "Guernsey" },
                { new Guid("d06a5082-b7cd-4a47-a1b2-7e098dcc3779"), "Cameroon" },
                { new Guid("d2f4db09-72c5-4096-b1b5-d6c88b431e1d"), "Mongolia" },
                { new Guid("d69bab21-1572-4dc3-bb7b-026a7cf8c85d"), "Israel" },
                { new Guid("d6c9e502-c9a8-4233-ae73-01f12c289a16"), "Australia" },
                { new Guid("d7ab9001-d0c9-4820-ba36-f5405f0cdef3"), "Liberia" },
                { new Guid("d7bce8b5-c832-4117-a068-2701b036ae14"), "Gibraltar" },
                { new Guid("d7d9636c-54b7-4d21-a647-15f1c214133c"), "Estonia" },
                { new Guid("d8e5d0bf-8b74-4801-a94f-80f864e579bc"), "Bulgaria" },
                { new Guid("dab8cdb2-a071-4221-a35d-9b82784133b5"), "Mali" },
                { new Guid("dba994bb-9587-449a-9770-45cc82c362db"), "Tokelau" },
                { new Guid("dc96ea49-0dc3-4b97-a642-c829e95d1e23"), "Saint Helena, Ascension and Tristan da Cunha" },
                { new Guid("de55d2a9-dd09-42c7-ba91-9e20b4a45264"), "British Virgin Islands" },
                { new Guid("debc78b4-02e3-4f72-a8db-a99e19d66591"), "Cayman Islands" },
                { new Guid("e070074a-200a-4f07-9b3a-76cf5999778b"), "Côte d'Ivoire" },
                { new Guid("e0785353-a28a-47d8-9104-80cfc4d542f0"), "Russia" },
                { new Guid("e33ef239-95db-4029-b083-fb92954928bd"), "Belarus" },
                { new Guid("e36d0899-77f8-4adf-bf80-b3aff6705043"), "Vatican City" },
                { new Guid("e379865e-4edf-4bf4-ac4e-5a05cf807ee1"), "Bosnia and Herzegovina" },
                { new Guid("e3bb6d19-be8a-45ce-8af4-05310c36bacb"), "Algeria" },
                { new Guid("e41e74ae-92b0-4b54-a556-7a62c85c92c2"), "Mozambique" },
                { new Guid("e63955a1-72d0-4b7a-bc62-2cd95d119c48"), "Eritrea" },
                { new Guid("e72dc41b-2dd1-49d0-a7eb-e7d00ce29c77"), "Turks and Caicos Islands" },
                { new Guid("e7a1d2f4-4990-42a6-90a3-c611bd170cd0"), "Burundi" },
                { new Guid("e822c07b-7591-4da2-a1ee-414519b47cf9"), "Samoa" },
                { new Guid("e8c4220b-088a-4b19-bd6c-4451134e65eb"), "São Tomé and Príncipe" },
                { new Guid("ea5e3512-e7ba-4fae-8f05-1befcf21485d"), "Albania" },
                { new Guid("eaddba12-a6ce-454e-9ab0-95c1868f7fb2"), "Burkina Faso" },
                { new Guid("eb171906-e539-4e5f-85ae-b96e8708b5b9"), "Seychelles" },
                { new Guid("ec889221-41c1-4ba7-a4ef-c83ac8533d5f"), "Guam" },
                { new Guid("edc9d174-328d-4938-bd38-9dcf3ff69270"), "Anguilla" },
                { new Guid("ee1062f5-50e0-4124-a549-f72ecd1b8e79"), "Curaçao" },
                { new Guid("ee89b984-c2e7-4aa0-b58b-805af4a7066d"), "Barbados" },
                { new Guid("eeaf3aa4-e55f-484c-b9f3-848ccadd8680"), "South Africa" },
                { new Guid("ef36beaf-a115-42a7-a2f1-d70d009214d2"), "Ecuador" },
                { new Guid("f154b3ab-b1cd-4ade-bc95-f675302dc07e"), "Nigeria" },
                { new Guid("f334df96-8401-499e-aa64-707558780d6e"), "Yemen" },
                { new Guid("f403c572-5074-4e17-af5c-9aa7411843e6"), "Niue" },
                { new Guid("f413380e-a5f6-4bf3-aae8-18c822e753e8"), "Iran" },
                { new Guid("f42782be-c23d-4e81-b527-956e80cd3dd3"), "Bonaire, Sint Eustatius and Saba" },
                { new Guid("f5a56ff0-5164-409c-bf94-00387d88067c"), "Armenia" },
                { new Guid("f75683a9-2eef-40b2-8cae-161a901011df"), "Indonesia" },
                { new Guid("fbcb52b2-d672-49a3-9b75-0d1dfee808e1"), "South Korea" },
                { new Guid("fd9104f6-e0bf-47fc-9a8d-6f2cdec5f41b"), "Panama" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("014c0ff1-749e-4ac6-a0fc-e98234c7027a"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("0151a452-26af-4738-bad6-3ae795202e72"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("01eb81ff-8a2a-4c4b-89a8-f09731c0a331"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("024bf634-43a6-4e1e-9fd4-30a370dbeae3"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("02ca7386-3933-4ca4-8182-fed0844cfb98"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("03b9bf26-a046-4ded-a7fc-5eb71cd38a0c"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("040094b2-9cf2-4ed3-b80b-495537385756"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("06b64d2a-4604-4449-a058-96e9a74a7730"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("0811c6d1-5127-46f8-812f-3e8305f512e8"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("0870901c-aa63-428a-8df5-a1501ffc0f64"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("0964a45a-7999-49aa-b77a-c91219fe58d1"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("09eb9844-01fa-40a9-898a-2550c21cb5ed"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("0b09fd69-e78c-4c1f-ab12-9f384f5ccc4c"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("0b4f30c3-859a-4c0e-9ebc-357eb331c26b"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("0b544cf3-29f5-424d-a8d3-af4260d91676"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("0cdd7aa3-a719-4e3e-bcaf-7c81794f9b97"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("1014c690-e374-48c8-8867-7416b882233d"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("113d1974-d4a2-488a-8b3e-eaea41da2e5a"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("12178c9b-a6a8-45cb-979d-d1d6f2f663b5"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("12ef9a50-cd1d-4f4c-9bb0-e4072fa7fa6c"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("133aba9a-dbbf-4a41-9197-1fef8d8bfdf4"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("142a43db-4a0e-4648-a529-e0e04f3c1775"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("15cb524f-b2f2-4c4b-a692-335ded995969"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("18a1d1ce-af31-43fb-b505-294e0747d6e4"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("1b22c378-0358-4e43-9674-4be0322aed36"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("1c03ce74-05d4-4477-b233-548892dfc199"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("1cbafe29-16af-43ee-a92a-8d8e5028f8eb"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("1cdf3607-8d77-4f3c-aa2e-36000c448e56"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("1de07372-8b66-4f33-8bde-ec5536f9a4db"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("1e48dc78-6159-49ab-ad63-7f728615d60a"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("1e7ce6c3-1e1f-4b6c-9805-38c4a3612e9f"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("1f85a095-ad46-44b1-b021-ec48890f5338"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("2076c25d-d138-40fc-b097-0866f7d7d7d0"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("20c4a425-e83f-47cf-b512-35bd248aba16"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("2438064b-ede8-4f76-b94b-0c40a779b17a"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("24817fef-c483-46ab-b0ad-d5fc9e363523"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("253999b9-dbae-4a99-892b-5c51fc1e307b"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("25b8a81f-2eda-4baf-8ca6-a478e1f95953"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("2670665e-9fb4-4510-a954-7b5dc90d2e3e"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("2827ecb6-5a77-4efe-be45-4aa7ff44d323"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("2c2d8dba-60c6-42ca-b638-b63cee99684b"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("2ea23c8e-f8db-46fa-b6a0-5b0cdbad089c"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("309207ef-773d-498d-9731-35496aacee26"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("31360617-66cf-47aa-81b8-6803981baba5"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("31af75d2-9ffe-4af3-b513-42587bc737c2"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("3256ab4a-e6b5-410a-a7dc-5c7ee2a06a4f"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("345e1c15-1749-4120-8e14-4ba91068903d"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("372680cc-b5fb-419e-8105-9fbc63f82f0b"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("3a1f1c35-cc05-427c-81e9-37340c0edaf1"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("3c6b5dc4-4292-467f-9eb4-2ad58b46db91"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("3cd4a661-5d42-4b9b-9772-6d78ad0f0392"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("3d011a53-818b-4d64-bd6a-dc9053cbf780"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("3e5c225d-f557-421f-a9c9-692739774ca0"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("406d8dda-9a35-47e4-a8f5-c3db5cac31b1"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("41180074-cef3-4506-b6b7-25f8ee61dab3"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("4207b075-41c5-4fb6-8d38-e8fd0c0c7a39"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("42b4ec74-92df-45d2-bd44-1fcb3dd00747"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("4324223e-bffe-4597-a02b-206ea2346e5b"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("466e3bea-c793-4247-b7e8-6e40a426ff40"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("47ae34fa-7783-46d4-beb5-e747e030499e"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("49428438-a01e-4640-ac46-153ce43b2777"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("49c8ef12-f9e3-40f9-9da3-d8307938fbab"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("4c8a82fb-b50c-4731-8c87-fd030494979f"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("4dea4bc6-038d-4f85-b602-35f1a4ddd04f"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("4ed0a492-98de-4f5b-b5c7-1ac49ced1895"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("4ee54804-e133-4246-9b6a-0ea84653e350"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("4f66f2b4-7fd3-4038-a75f-54946aa45f64"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("4f75ed15-ea8f-4175-a8f6-121cfb1d22ab"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("50a60be6-c778-4770-a7a7-f43c46b3851e"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("51ce8d1b-15ef-44b0-92f6-047b0661779b"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("527977b0-9656-4e6f-8965-405f0d25b6b8"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("54ec58d6-d89e-46ed-b7df-55bf4c45d027"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("558569e7-4ce2-46c5-b6a6-f775c146bb57"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("5b0464a9-80da-48f8-82e7-c51077bf8cf7"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("5d29eec4-8b9f-4491-9640-addff00611e4"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("5d7954e0-fdbb-4d74-8047-bd4c316521ef"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("5e066898-0311-4ec3-ae92-53864c361c0b"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("5e85f92a-ae9e-4820-a8ef-3932772120d1"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("600e98f7-84eb-4a81-982e-31ad1ed8dcdf"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("60cbf484-34cc-4b0a-8d22-4be987b52073"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("62c6ced9-06e5-4012-bc5b-dd9a6225bdb4"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("63588133-5cc4-4c85-be66-01b490dd732e"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("64e644f2-46a3-4e46-91ca-46eff871aeef"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("65ae086a-1530-4da8-a513-a0145ad7d9c4"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("65c89f75-5f0c-4f37-b6c3-6815db434d24"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("664507be-5e71-4847-a267-d6ce98894ad5"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("67bf940e-d039-4efb-bb7d-6954c595e959"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("68f683a6-7704-4c7e-bf98-d422f400fda8"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("6910589d-143b-4dbd-90cf-b0d51e9961cf"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("693fd0d5-8462-4a7c-b2cb-1e4254b1e4e2"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("69b573b5-316d-490c-8708-b982e5564a1a"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("69f1ae2f-834d-46fe-a067-a7ee8cee69f5"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("6a52a99b-e79a-41d7-8244-054f78ad1bb4"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("6ad2ffea-1db8-4258-9253-f5d5a89ccc2d"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("6ad5120b-fb80-4fe2-b13f-885a0d860e0a"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("6ae67ee1-8a29-4b2e-94b9-ba31db170fe9"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("6b56d1da-d0c9-4cb0-adc5-3b7844899b0b"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("6ce789d1-5ba2-4fbb-bf28-cd269f1f9227"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("6de3d5d5-b555-4ede-81f6-1f18a9c30876"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("6e033275-5992-4127-bf83-e935619747b9"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("6ec49020-37fb-4eda-8e2d-e372ccc7f844"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("6f5c2463-8ea7-4224-844b-c3e3da3d96e4"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("70354540-f118-48ea-83cd-4f2dff48da1a"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("70fd3c54-cb78-419d-a49c-15ad2818c38c"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("724cef03-d5b4-4710-b5da-3a4cd0400ecd"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("728383e0-927e-4f99-b00b-d13fce6ecf2e"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("74f2e195-7d54-4528-ba53-f6dd2b4c9596"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("7646608b-1a49-4a19-81fd-52fb597b6ec1"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("78f0f117-dd60-4996-8435-87b20f57aead"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("792c254d-36a5-4844-9c66-e4e151191451"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("7e146d28-3504-4992-a1ba-a7b565da7abf"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("7f80c951-e4d1-4693-a559-51eda0107e31"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("860b2bea-c8fa-415f-8562-687d29f2f9e0"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("86530fa0-785c-433a-a582-f79e37689fb2"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("86b3b7f4-6884-434f-b9bc-e84e8f8c9147"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("87035350-6495-4a5e-871a-c45f99e21f29"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("88c85897-d723-4ad7-a710-e695358607b6"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("88e4c939-5ba9-409d-867d-9fe5563093ca"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("89b446a8-c811-4c07-8b62-3409041266c0"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("89b58eff-17cf-4945-9332-28bfbcb1eb3a"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("89f4dc87-0436-424c-96c0-4670d3c9d112"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("8a60b08e-f63d-4c53-886b-4fcc67bc2b47"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("8ac115d9-05e8-4816-8f77-02b8c35b7902"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("8b36b042-fab5-4108-b56d-bcddd1572f64"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("8cb7cb31-07f3-4a83-af30-2b5cb1db6695"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("8d4cc2ab-4aac-486c-aaf0-cc1ce5a13c1e"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("90882398-8579-4c16-917e-16ceac9ad942"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("92957162-d7a4-49ac-89ef-36ada01433da"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("93a0e858-0c86-46d4-a242-8cb8c63c215f"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("9431a7e5-62f5-4327-b4fa-7359bee48933"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("9495e34b-1c2c-47c2-b3c9-4464fb5407a3"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("94d22503-4a6b-4aa5-8796-e56720b2c90b"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("94e1656e-cf06-456b-8987-78514fb0e7f0"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("95df46d4-5af4-4350-92fd-8681db164a57"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("960338cc-a3cb-4bed-88a4-470b5376e299"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("9653a7f3-1e82-4088-ae81-060121a9a521"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("97bd6e92-6c9e-4cf4-ae90-7ea152b0303e"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("986a214d-3471-45b6-bfb2-4606ec734a11"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("98d9d653-280d-48ac-b439-893ff7fce743"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("9aa8d3a8-54a5-494b-acaf-bc4f68285b71"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("9b74485f-eaed-4f43-a759-4ee97f5d4bd9"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("9c070a47-dd51-44ff-97fc-44f4d15f6a04"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("9c28ec3d-df7d-4c0d-92dc-f80b8c6665d0"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("9d31551c-66d4-42ab-87ac-71f9946ab6fd"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("9db6fbe1-c212-4a0d-a1b2-a7316107cce2"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("9eb2f692-5c62-406e-8182-e8b0538d0342"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("9f116b68-d2da-4dbf-9664-45ca22b41c82"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("9f8577cf-9014-47d3-afd4-2f515ab30150"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("9fb0d26d-a2fb-4039-8920-1ba21d9e70fc"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("a0fa328b-5e89-4f87-a992-11766ceecf1a"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("a1e2eb2b-43b4-41c7-9600-7cbdd169297a"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("a238ec04-9996-4ac3-ad25-b750f0c9f45a"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("a5b4b9a0-2a2c-4f01-8b25-69d66b946ce2"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("a6d17b3b-e76f-4d23-a222-17f3b82f609b"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("a71410a7-6d51-4e79-9001-1da2e12846c9"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("a83a7361-6b8d-4bad-a270-14c0a85d9e0c"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("a9b1be5d-768d-4ba1-88e7-f3c34e10dcdc"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("aa845649-3e2a-4607-aab9-49cd24368e78"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("ab3287d3-673a-4ec5-9c96-0570612046f2"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("ac3b02e0-77cf-49be-a8b9-2cde9c431477"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("acbaf0f2-8558-42f8-8525-7b2e0ec41158"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("aced0d1c-fb09-40db-b944-e5cce4385696"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("ad45dd54-2b0c-49a6-b0a8-904afe05eeb5"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("ae0f96e0-ce22-44d8-a09d-10a656848b4c"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("af832d1d-7524-4dbf-8c66-b185a3d02201"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("af952b43-81f1-404d-8167-a5a18f95d189"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("af993fd8-8662-4ba3-9dff-fe65ebb43bc5"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("b0da4708-9541-4dcd-b4b1-2d21a8ad2602"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("b1a48f98-4939-42ad-b1ef-b926139d1e59"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("b2141507-9d74-47c7-924c-76ba1bb122fd"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("b4c32c85-d088-4df2-81c2-eb701d0479f0"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("b7cb8db6-1a5e-4d11-b447-810a62026914"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("b841cb4d-0908-46d2-a9c9-4bae6a905460"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("b891be8e-791b-4946-b1a9-202a3354e22f"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("b8a103d6-665f-45d1-b87f-f5b0b74cab1d"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("bc3bd320-b46a-40fa-97dd-1473cb1f734c"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("bc3e9ddc-47f4-4ad0-9a06-7bb7152332e3"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("bdb93c5b-923e-4beb-b75f-4d25c11fc3f3"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("bdf07169-87df-41ab-97a3-55e16153c53d"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("be81a19e-4b8d-45a0-93b3-8e5a3e373ecb"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("bec70bbc-e5c7-42a0-ac57-e0d6aea39a28"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c021c6fb-8f89-42d2-9f34-77aae5604a54"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c067f8cb-1bd8-455d-b1ed-2064e8fc9e54"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c13e6afc-e82f-4287-917f-0e9b9469aa4b"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c147906b-c0fe-405a-89cc-0f35706e32b9"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c1f6d653-9c0a-4cc2-b7d2-a5943abd3228"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c248f5d7-1239-49a0-af2c-13a730f18670"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c2581f0a-957f-48a5-bd9b-0e9feab79199"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c31bcce1-b9f5-4b20-87e8-055e668683b1"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c368a654-e16b-4a73-86e5-b6594622f5ee"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c4d52d66-7232-4a14-b96c-5318ea3b7956"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c5283f48-c756-4ae2-ac83-68a0e67244ec"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c749841f-ba76-48aa-b0b5-2ee241b763dc"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c85ce710-5f20-481f-b5da-81964c065b70"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c882aa6f-13fe-4861-bbc8-651ca5f500a5"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c9ba7567-af01-4777-bbe6-1396215d1ab3"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("c9ea3c0c-e6ab-412f-b760-069a2d0dc0f9"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("ca08585e-a694-46fd-99ec-169db31cd1dd"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("ca9d74dc-17cc-4c66-9ed6-cf3b1dd9f7fa"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("cd7d59b6-0210-4ab5-a220-56aa667cc855"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("ce113d38-b1e9-4406-b30b-075d2fcc90ae"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("cf82f714-f9f4-4bd8-b83d-16425de43016"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("d06a5082-b7cd-4a47-a1b2-7e098dcc3779"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("d2f4db09-72c5-4096-b1b5-d6c88b431e1d"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("d69bab21-1572-4dc3-bb7b-026a7cf8c85d"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("d6c9e502-c9a8-4233-ae73-01f12c289a16"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("d7ab9001-d0c9-4820-ba36-f5405f0cdef3"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("d7bce8b5-c832-4117-a068-2701b036ae14"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("d7d9636c-54b7-4d21-a647-15f1c214133c"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("d8e5d0bf-8b74-4801-a94f-80f864e579bc"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("dab8cdb2-a071-4221-a35d-9b82784133b5"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("dba994bb-9587-449a-9770-45cc82c362db"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("dc96ea49-0dc3-4b97-a642-c829e95d1e23"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("de55d2a9-dd09-42c7-ba91-9e20b4a45264"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("debc78b4-02e3-4f72-a8db-a99e19d66591"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("e070074a-200a-4f07-9b3a-76cf5999778b"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("e0785353-a28a-47d8-9104-80cfc4d542f0"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("e33ef239-95db-4029-b083-fb92954928bd"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("e36d0899-77f8-4adf-bf80-b3aff6705043"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("e379865e-4edf-4bf4-ac4e-5a05cf807ee1"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("e3bb6d19-be8a-45ce-8af4-05310c36bacb"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("e41e74ae-92b0-4b54-a556-7a62c85c92c2"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("e63955a1-72d0-4b7a-bc62-2cd95d119c48"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("e72dc41b-2dd1-49d0-a7eb-e7d00ce29c77"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("e7a1d2f4-4990-42a6-90a3-c611bd170cd0"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("e822c07b-7591-4da2-a1ee-414519b47cf9"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("e8c4220b-088a-4b19-bd6c-4451134e65eb"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("ea5e3512-e7ba-4fae-8f05-1befcf21485d"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("eaddba12-a6ce-454e-9ab0-95c1868f7fb2"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("eb171906-e539-4e5f-85ae-b96e8708b5b9"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("ec889221-41c1-4ba7-a4ef-c83ac8533d5f"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("edc9d174-328d-4938-bd38-9dcf3ff69270"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("ee1062f5-50e0-4124-a549-f72ecd1b8e79"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("ee89b984-c2e7-4aa0-b58b-805af4a7066d"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("eeaf3aa4-e55f-484c-b9f3-848ccadd8680"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("ef36beaf-a115-42a7-a2f1-d70d009214d2"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("f154b3ab-b1cd-4ade-bc95-f675302dc07e"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("f334df96-8401-499e-aa64-707558780d6e"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("f403c572-5074-4e17-af5c-9aa7411843e6"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("f413380e-a5f6-4bf3-aae8-18c822e753e8"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("f42782be-c23d-4e81-b527-956e80cd3dd3"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("f5a56ff0-5164-409c-bf94-00387d88067c"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("f75683a9-2eef-40b2-8cae-161a901011df"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("fbcb52b2-d672-49a3-9b75-0d1dfee808e1"));

        migrationBuilder.DeleteData(
            table: "Countries",
            keyColumn: "CountryID",
            keyValue: new Guid("fd9104f6-e0bf-47fc-9a8d-6f2cdec5f41b"));

        migrationBuilder.AlterColumn<string>(
            name: "CountryName",
            table: "Countries",
            type: "nvarchar(max)",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");
    }
}
