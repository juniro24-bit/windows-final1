namespace _9장장
{
    partial class _11장
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ListViewItem listViewItem1 = new ListViewItem(new string[] { "대한민국", "서울", "아시아", "5천만명", "082" }, 1);
            ListViewItem listViewItem2 = new ListViewItem(new string[] { "미국", "워싱턴", "아메리카", "3.4억명", "07" }, 2);
            ListViewItem listViewItem3 = new ListViewItem(new string[] { "프랑스", "파리", "유럽", "2.0억명", "033" }, 3);
            ListViewItem listViewItem4 = new ListViewItem(new string[] { "이집트", "카이로", "아메리카", "1.8억명", "047" }, 6);
            ListViewItem listViewItem5 = new ListViewItem(new string[] { "호주", "멜브론", "오세아니아", "0.3억명", "061" }, 0);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(_11장));
            TreeNode treeNode1 = new TreeNode("바탕화면");
            TreeNode treeNode2 = new TreeNode("다운로드");
            TreeNode treeNode3 = new TreeNode("C\\");
            TreeNode treeNode4 = new TreeNode("D\\");
            TreeNode treeNode5 = new TreeNode("내 컴퓨터", 22, 40, new TreeNode[] { treeNode1, treeNode2, treeNode3, treeNode4 });
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            imageList3 = new ImageList(components);
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton4 = new RadioButton();
            radioButton5 = new RadioButton();
            imageList1 = new ImageList(components);
            imageList2 = new ImageList(components);
            comboBox1 = new ComboBox();
            label1 = new Label();
            treeView1 = new TreeView();
            button1 = new Button();
            button2 = new Button();
            textBox1 = new TextBox();
            domainUpDown1 = new DomainUpDown();
            button3 = new Button();
            numericUpDown1 = new NumericUpDown();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            trackBar1 = new TrackBar();
            timer1 = new System.Windows.Forms.Timer(components);
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            SuspendLayout();
            // 
            // listView1
            // 
            listView1.BackColor = SystemColors.InactiveCaption;
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            listView1.Items.AddRange(new ListViewItem[] { listViewItem1, listViewItem2, listViewItem3, listViewItem4, listViewItem5 });
            listView1.LargeImageList = imageList3;
            listView1.Location = new Point(12, 62);
            listView1.Name = "listView1";
            listView1.Size = new Size(427, 177);
            listView1.SmallImageList = imageList3;
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "국가명";
            columnHeader1.Width = 100;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "수도";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 80;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "지역";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "인구";
            columnHeader4.TextAlign = HorizontalAlignment.Center;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "국가번호";
            columnHeader5.TextAlign = HorizontalAlignment.Center;
            columnHeader5.Width = 80;
            // 
            // imageList3
            // 
            imageList3.ColorDepth = ColorDepth.Depth8Bit;
            imageList3.ImageStream = (ImageListStreamer)resources.GetObject("imageList3.ImageStream");
            imageList3.TransparentColor = Color.Transparent;
            imageList3.Images.SetKeyName(0, "뉴질랜드.png");
            imageList3.Images.SetKeyName(1, "대한민국.png");
            imageList3.Images.SetKeyName(2, "미국.png");
            imageList3.Images.SetKeyName(3, "브라질.png");
            imageList3.Images.SetKeyName(4, "스위스.png");
            imageList3.Images.SetKeyName(5, "이집트.png");
            imageList3.Images.SetKeyName(6, "캐나다.png");
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(12, 12);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(105, 19);
            radioButton1.TabIndex = 1;
            radioButton1.TabStop = true;
            radioButton1.Text = "큰 아이콘 보기";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(123, 12);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(117, 19);
            radioButton2.TabIndex = 2;
            radioButton2.TabStop = true;
            radioButton2.Text = "작은 아이콘 보기";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(246, 12);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(77, 19);
            radioButton3.TabIndex = 3;
            radioButton3.TabStop = true;
            radioButton3.Text = "목록 보기";
            radioButton3.UseVisualStyleBackColor = true;
            radioButton3.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Location = new Point(12, 37);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(77, 19);
            radioButton4.TabIndex = 4;
            radioButton4.TabStop = true;
            radioButton4.Text = "타일 보기";
            radioButton4.UseVisualStyleBackColor = true;
            radioButton4.CheckedChanged += radioButton4_CheckedChanged;
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.Location = new Point(123, 37);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(89, 19);
            radioButton5.TabIndex = 5;
            radioButton5.TabStop = true;
            radioButton5.Text = "자세히 보기";
            radioButton5.UseVisualStyleBackColor = true;
            radioButton5.CheckedChanged += radioButton5_CheckedChanged;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth8Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "Actions_5847.ico");
            imageList1.Images.SetKeyName(1, "ActiveServerPage(asp)_11272.ico");
            imageList1.Images.SetKeyName(2, "AllLoadedTests_8546.ico");
            imageList1.Images.SetKeyName(3, "Assembly_6212.ico");
            imageList1.Images.SetKeyName(4, "Assembly-excluded_5817.ico");
            imageList1.Images.SetKeyName(5, "Association.ico");
            imageList1.Images.SetKeyName(6, "Association_12860.ico");
            imageList1.Images.SetKeyName(7, "AssociationEditor_5849.ico");
            imageList1.Images.SetKeyName(8, "BarSeries_12624.ico");
            imageList1.Images.SetKeyName(9, "Battery.ico");
            imageList1.Images.SetKeyName(10, "bios.ico");
            imageList1.Images.SetKeyName(11, "BorderElement_10699.ico");
            imageList1.Images.SetKeyName(12, "Branch_13220.ico");
            imageList1.Images.SetKeyName(13, "BrokenlinktoFile_431_24.ico");
            imageList1.Images.SetKeyName(14, "Bullets_11690.ico");
            imageList1.Images.SetKeyName(15, "CABProject_5818.ico");
            imageList1.Images.SetKeyName(16, "cctprojectnode_ID09.ico");
            imageList1.Images.SetKeyName(17, "CheckBox_669.ico");
            imageList1.Images.SetKeyName(18, "ClassIcon.ico");
            imageList1.Images.SetKeyName(19, "Clearallrequests_8816.ico");
            imageList1.Images.SetKeyName(20, "CloudStorageContainer.ico");
            imageList1.Images.SetKeyName(21, "CloudStorageContainerCollection.ico");
            imageList1.Images.SetKeyName(22, "ColorSelectionTool_202.ico");
            imageList1.Images.SetKeyName(23, "CompiledMSHelpFile_11556.ico");
            imageList1.Images.SetKeyName(24, "componentcategory.ico");
            imageList1.Images.SetKeyName(25, "ComponentDiagramFile_componentdiagram_13449.ico");
            imageList1.Images.SetKeyName(26, "computersystemproduct.ico");
            imageList1.Images.SetKeyName(27, "Conditions_5855.ico");
            imageList1.Images.SetKeyName(28, "Counter_5730.ico");
            imageList1.Images.SetKeyName(29, "CPPWMIEventProvider_7864.ico");
            imageList1.Images.SetKeyName(30, "CustomActions_6334.ico");
            imageList1.Images.SetKeyName(31, "CustomActionsEditor_5850.ico");
            imageList1.Images.SetKeyName(32, "DatabaseProject_7342.ico");
            imageList1.Images.SetKeyName(33, "DataGrid_674.ico");
            imageList1.Images.SetKeyName(34, "DataTable_8468.ico");
            imageList1.Images.SetKeyName(35, "DBSchema_12823.ico");
            imageList1.Images.SetKeyName(36, "DeadLetterMessages_5733.ico");
            imageList1.Images.SetKeyName(37, "Delegate_8339.ico");
            imageList1.Images.SetKeyName(38, "DeploymentDiagram(SubsystemMapper)_11298.ico");
            imageList1.Images.SetKeyName(39, "DGSL_file_type.ico");
            imageList1.Images.SetKeyName(40, "Diagram_8283.ico");
            imageList1.Images.SetKeyName(41, "DialogGroup_5846.ico");
            imageList1.Images.SetKeyName(42, "DisplayConfiguration.ico");
            imageList1.Images.SetKeyName(43, "dmaChannel.ico");
            imageList1.Images.SetKeyName(44, "DriverTestCancelledResult.ico");
            imageList1.Images.SetKeyName(45, "DriverTestPassingResult.ico");
            imageList1.Images.SetKeyName(46, "drivervxd.ico");
            imageList1.Images.SetKeyName(47, "Editdatasetwithdesigner_8449.ico");
            imageList1.Images.SetKeyName(48, "EllipseElement_10707.ico");
            imageList1.Images.SetKeyName(49, "Enumeration_8335.ico");
            imageList1.Images.SetKeyName(50, "Error_6206.ico");
            imageList1.Images.SetKeyName(51, "Error_grey_677_16x16.ico");
            imageList1.Images.SetKeyName(52, "Error_red.ico");
            imageList1.Images.SetKeyName(53, "Error_red_16x16_cyan.ico");
            imageList1.Images.SetKeyName(54, "EventLog_5735.ico");
            imageList1.Images.SetKeyName(55, "EventLogFailureAudit_5737.ico");
            imageList1.Images.SetKeyName(56, "EventLogSuccessAudit_5739.ico");
            imageList1.Images.SetKeyName(57, "Extend_13492.ico");
            imageList1.Images.SetKeyName(58, "ExtendedStoredProcedure_8284.ico");
            imageList1.Images.SetKeyName(59, "ExtensionManager_vsix_OSReg.ico");
            imageList1.Images.SetKeyName(60, "ExtensionManager_vsixproject.ico");
            imageList1.Images.SetKeyName(61, "FeatureNotAvailable_5734.ico");
            imageList1.Images.SetKeyName(62, "FeatureNotAvailable_5734_12x12_16x.ico");
            imageList1.Images.SetKeyName(63, "FeatureNotAvailable_5734_12x12_16x_cyan.ico");
            imageList1.Images.SetKeyName(64, "FeatureNotAvailable_5734_cyan.ico");
            imageList1.Images.SetKeyName(65, "FieldsHeader.ico");
            imageList1.Images.SetKeyName(66, "filedownload.ico");
            imageList1.Images.SetKeyName(67, "File-exclude_5820.ico");
            imageList1.Images.SetKeyName(68, "FileSystemEditor_5852.ico");
            imageList1.Images.SetKeyName(69, "FillTool_204.ico");
            imageList1.Images.SetKeyName(70, "Find_5650.ico");
            imageList1.Images.SetKeyName(71, "Flagthread_7317.ico");
            imageList1.Images.SetKeyName(72, "FloppyDrive.ico");
            imageList1.Images.SetKeyName(73, "Folder(special)_5843.ico");
            imageList1.Images.SetKeyName(74, "Folder(special-open)_5844.ico");
            imageList1.Images.SetKeyName(75, "Folder_6221.ico");
            imageList1.Images.SetKeyName(76, "Folder_6222.ico");
            imageList1.Images.SetKeyName(77, "Font_6007.ico");
            imageList1.Images.SetKeyName(78, "GenericVSEditor_9905.ico");
            imageList1.Images.SetKeyName(79, "GenericVSProject_9906.ico");
            imageList1.Images.SetKeyName(80, "GenericVSToolWindowRepresentation_9908.ico");
            imageList1.Images.SetKeyName(81, "GlobalApplicationClass(asax)_443.ico");
            imageList1.Images.SetKeyName(82, "GotoNextRow_289.ico");
            imageList1.Images.SetKeyName(83, "GoToSourceCode_6546.ico");
            imageList1.Images.SetKeyName(84, "GroupBy_284.ico");
            imageList1.Images.SetKeyName(85, "HardDrive_9462.ico");
            imageList1.Images.SetKeyName(86, "HiddenFolder_427.ico");
            imageList1.Images.SetKeyName(87, "HiddenFolder_428.ico");
            imageList1.Images.SetKeyName(88, "HTMLPage(HTM)_825.ico");
            imageList1.Images.SetKeyName(89, "Index_8287.ico");
            imageList1.Images.SetKeyName(90, "Information_blue_6227.ico");
            imageList1.Images.SetKeyName(91, "Information_blue_6227_16x16_cyan.ico");
            imageList1.Images.SetKeyName(92, "infrareddevice.ico");
            imageList1.Images.SetKeyName(93, "InputParameter_8288.ico");
            imageList1.Images.SetKeyName(94, "Instance_5746.ico");
            imageList1.Images.SetKeyName(95, "IntelliTrace.ico");
            imageList1.Images.SetKeyName(96, "Interface_612.ico");
            imageList1.Images.SetKeyName(97, "JournalMessages_5742.ico");
            imageList1.Images.SetKeyName(98, "KeyOutput_8167.ico");
            imageList1.Images.SetKeyName(99, "LaunchConditionsEditor_259.ico");
            imageList1.Images.SetKeyName(100, "LayerDiagramfile_layerdiagram_13450.ico");
            imageList1.Images.SetKeyName(101, "Library_6213.ico");
            imageList1.Images.SetKeyName(102, "LinkedServer_12789.ico");
            imageList1.Images.SetKeyName(103, "ListsofTests_8643.ico");
            imageList1.Images.SetKeyName(104, "ListView_687.ico");
            imageList1.Images.SetKeyName(105, "LOBSystemInstance.ico");
            imageList1.Images.SetKeyName(106, "LockControls_322.ico");
            imageList1.Images.SetKeyName(107, "logicalmemoryconfiguration.ico");
            imageList1.Images.SetKeyName(108, "Login_6031.ico");
            imageList1.Images.SetKeyName(109, "LoginScreen_7349.ico");
            imageList1.Images.SetKeyName(110, "MainMenuControl_688.ico");
            imageList1.Images.SetKeyName(111, "MasterPage_6478.ico");
            imageList1.Images.SetKeyName(112, "Measure.ico");
            imageList1.Images.SetKeyName(113, "memoryarray.ico");
            imageList1.Images.SetKeyName(114, "memorydevice.ico");
            imageList1.Images.SetKeyName(115, "MemoryWindow_6537.ico");
            imageList1.Images.SetKeyName(116, "MergeModule-exclude_5824.ico");
            imageList1.Images.SetKeyName(117, "MergeModuleReference_6335.ico");
            imageList1.Images.SetKeyName(118, "MergeModuleReference-excluded_6336.ico");
            imageList1.Images.SetKeyName(119, "Method_636.ico");
            imageList1.Images.SetKeyName(120, "MethodInstance.ico");
            imageList1.Images.SetKeyName(121, "ModelingProject_13455.ico");
            imageList1.Images.SetKeyName(122, "motherboarddevice.ico");
            imageList1.Images.SetKeyName(123, "MovePrevious_7195.ico");
            imageList1.Images.SetKeyName(124, "MSHelpCollectionDefinitionFile_11560.ico");
            imageList1.Images.SetKeyName(125, "MSNETFrameworkDependencies_9538.ico");
            imageList1.Images.SetKeyName(126, "MultipleOutput-exclude_5825.ico");
            imageList1.Images.SetKeyName(127, "NavigateBackwards_6270.ico");
            imageList1.Images.SetKeyName(128, "NavigateForward_6271.ico");
            imageList1.Images.SetKeyName(129, "NegativeAcknowledgementMessage_5745.ico");
            imageList1.Images.SetKeyName(130, "networkadapter.ico");
            imageList1.Images.SetKeyName(131, "networkadapterconfiguration.ico");
            imageList1.Images.SetKeyName(132, "NetworkMixnode_8709.ico");
            imageList1.Images.SetKeyName(133, "NewSolutionFolder_6289.ico");
            imageList1.Images.SetKeyName(134, "ODBCAttribute.ico");
            imageList1.Images.SetKeyName(135, "OneLevelUp_5834.ico");
            imageList1.Images.SetKeyName(136, "Open_6296.ico");
            imageList1.Images.SetKeyName(137, "OutputParameter_8289.ico");
            imageList1.Images.SetKeyName(138, "PageFile.ico");
            imageList1.Images.SetKeyName(139, "ParallelPort.ico");
            imageList1.Images.SetKeyName(140, "ParametersInfo_2423.ico");
            imageList1.Images.SetKeyName(141, "patchpackage.ico");
            imageList1.Images.SetKeyName(142, "PencilTool_206.ico");
            imageList1.Images.SetKeyName(143, "Permission_12796.ico");
            imageList1.Images.SetKeyName(144, "pnpentity.ico");
            imageList1.Images.SetKeyName(145, "PositiveAcknowledgementMessage_5748.ico");
            imageList1.Images.SetKeyName(146, "PotsModem.ico");
            imageList1.Images.SetKeyName(147, "PrepareProcess.ico");
            imageList1.Images.SetKeyName(148, "Print_11009.ico");
            imageList1.Images.SetKeyName(149, "PrivateQueue_5749.ico");
            imageList1.Images.SetKeyName(150, "Procedure_8937.ico");
            imageList1.Images.SetKeyName(151, "processes_5760.ico");
            imageList1.Images.SetKeyName(152, "Processor.ico");
            imageList1.Images.SetKeyName(153, "PropertyIcon.ico");
            imageList1.Images.SetKeyName(154, "PublicQueue_5750.ico");
            imageList1.Images.SetKeyName(155, "RegistryEditor_5838.ico");
            imageList1.Images.SetKeyName(156, "RegistryValueforBinaryType_5839.ico");
            imageList1.Images.SetKeyName(157, "RegistryValueforStringType_5840.ico");
            imageList1.Images.SetKeyName(158, "Relation_8467.ico");
            imageList1.Images.SetKeyName(159, "Reports-collapsed_12995.ico");
            imageList1.Images.SetKeyName(160, "ReturnValue_8291.ico");
            imageList1.Images.SetKeyName(161, "RolesNode_Valid_Closed.ico");
            imageList1.Images.SetKeyName(162, "Rules.ico");
            imageList1.Images.SetKeyName(163, "Save_6530.ico");
            imageList1.Images.SetKeyName(164, "ScriptFile_452.ico");
            imageList1.Images.SetKeyName(165, "scsicontroller.ico");
            imageList1.Images.SetKeyName(166, "SequenceDiagramFile_sequencediagram_13452.ico");
            imageList1.Images.SetKeyName(167, "Server_5720.ico");
            imageList1.Images.SetKeyName(168, "ServerProject.ico");
            imageList1.Images.SetKeyName(169, "ServicePause_5722.ico");
            imageList1.Images.SetKeyName(170, "Services_5724.ico");
            imageList1.Images.SetKeyName(171, "ServicesStop_5725.ico");
            imageList1.Images.SetKeyName(172, "ServiceStart_5723.ico");
            imageList1.Images.SetKeyName(173, "ServiceUnknown_5726.ico");
            imageList1.Images.SetKeyName(174, "Setup_6331.ico");
            imageList1.Images.SetKeyName(175, "SetupProjectWizard_5827.ico");
            imageList1.Images.SetKeyName(176, "setup-v.ico");
            imageList1.Images.SetKeyName(177, "Shortcut_8169.ico");
            imageList1.Images.SetKeyName(178, "ShowDiagramPane_280.ico");
            imageList1.Images.SetKeyName(179, "ShowPerformanceSession_7015.ico");
            imageList1.Images.SetKeyName(180, "ShowResultsPane_282.ico");
            imageList1.Images.SetKeyName(181, "ShowStartPage_6283.ico");
            imageList1.Images.SetKeyName(182, "SingleMessage_5727.ico");
            imageList1.Images.SetKeyName(183, "SingleOutput_8170.ico");
            imageList1.Images.SetKeyName(184, "SingleOutput-exclude_5830.ico");
            imageList1.Images.SetKeyName(185, "SoftwareDefinitionModel_11321.ico");
            imageList1.Images.SetKeyName(186, "Soundfile_461.ico");
            imageList1.Images.SetKeyName(187, "SQLServer_5728.ico");
            imageList1.Images.SetKeyName(188, "Strings_7959.ico");
            imageList1.Images.SetKeyName(189, "StyleSheet(css)_7483.ico");
            imageList1.Images.SetKeyName(190, "Table_748.ico");
            imageList1.Images.SetKeyName(191, "tapedrive.ico");
            imageList1.Images.SetKeyName(192, "TeamProjectCollection_12999.ico");
            imageList1.Images.SetKeyName(193, "TestsNotinaList_8548.ico");
            imageList1.Images.SetKeyName(194, "TFSServer_13310.ico");
            imageList1.Images.SetKeyName(195, "ToggleOfficeKeyboardScheme_7508.ico");
            imageList1.Images.SetKeyName(196, "ToolBarControl_710.ico");
            imageList1.Images.SetKeyName(197, "Type_527.ico");
            imageList1.Images.SetKeyName(198, "TypeDefinition_521.ico");
            imageList1.Images.SetKeyName(199, "UMLModelFile_13454.ico");
            imageList1.Images.SetKeyName(200, "uninterruptablepowersupply.ico");
            imageList1.Images.SetKeyName(201, "Union_534.ico");
            imageList1.Images.SetKeyName(202, "UniqueKey_8270.ico");
            imageList1.Images.SetKeyName(203, "usbcontroller.ico");
            imageList1.Images.SetKeyName(204, "UseCaseDiagramFile_usecasediagram_13447.ico");
            imageList1.Images.SetKeyName(205, "UserDefinedDataType_8271.ico");
            imageList1.Images.SetKeyName(206, "UserInterfaceEditor_5845.ico");
            imageList1.Images.SetKeyName(207, "videocontroller.ico");
            imageList1.Images.SetKeyName(208, "View_8933.ico");
            imageList1.Images.SetKeyName(209, "VirtualMachine.ico");
            imageList1.Images.SetKeyName(210, "VirtualMachines.ico");
            imageList1.Images.SetKeyName(211, "VSNETWebServiceDynamicDiscovery_8215.ico");
            imageList1.Images.SetKeyName(212, "Warning_grey_7315_16x16.ico");
            imageList1.Images.SetKeyName(213, "Warning_yellow_7231.ico");
            imageList1.Images.SetKeyName(214, "Warning_yellow_7231_16x16_cyan.ico");
            imageList1.Images.SetKeyName(215, "Warning_yellow_7231_31x32.ico");
            imageList1.Images.SetKeyName(216, "warning_yellow_7231_31x32_cyan.ico");
            imageList1.Images.SetKeyName(217, "WCFDataServices.ico");
            imageList1.Images.SetKeyName(218, "WebCustomControl(ASCX)_816.ico");
            imageList1.Images.SetKeyName(219, "WebForm(ASPX)_815.ico");
            imageList1.Images.SetKeyName(220, "WebForm(ASPX)_815_color.ico");
            imageList1.Images.SetKeyName(221, "WebFormTemplate_11274.ico");
            imageList1.Images.SetKeyName(222, "WebUserControl(ascx)_11270.ico");
            imageList1.Images.SetKeyName(223, "WindowsForm_817.ico");
            imageList1.Images.SetKeyName(224, "WindowsGroups_7309.ico");
            imageList1.Images.SetKeyName(225, "wmi_task.ico");
            imageList1.Images.SetKeyName(226, "XMLFile_828.ico");
            imageList1.Images.SetKeyName(227, "XMLSchema_798.ico");
            imageList1.Images.SetKeyName(228, "XSLTTransformfile_829.ico");
            // 
            // imageList2
            // 
            imageList2.ColorDepth = ColorDepth.Depth8Bit;
            imageList2.ImageStream = (ImageListStreamer)resources.GetObject("imageList2.ImageStream");
            imageList2.TransparentColor = Color.Transparent;
            imageList2.Images.SetKeyName(0, "app.ico");
            imageList2.Images.SetKeyName(1, "blankcd.ico");
            imageList2.Images.SetKeyName(2, "cab.ico");
            imageList2.Images.SetKeyName(3, "camera.ico");
            imageList2.Images.SetKeyName(4, "cdmusic.ico");
            imageList2.Images.SetKeyName(5, "cellphone.ico");
            imageList2.Images.SetKeyName(6, "CONTACTS.ICO");
            imageList2.Images.SetKeyName(7, "document.ico");
            imageList2.Images.SetKeyName(8, "fax.ico");
            imageList2.Images.SetKeyName(9, "folderopen.ico");
            imageList2.Images.SetKeyName(10, "fonfile.ico");
            imageList2.Images.SetKeyName(11, "fonfont.ico");
            imageList2.Images.SetKeyName(12, "GenericMusicDoc.ico");
            imageList2.Images.SetKeyName(13, "GenericPicDoc.ico");
            imageList2.Images.SetKeyName(14, "GenMixedMediaDoc.ico");
            imageList2.Images.SetKeyName(15, "GenVideoDoc.ico");
            imageList2.Images.SetKeyName(16, "globe.ico");
            imageList2.Images.SetKeyName(17, "group.ico");
            imageList2.Images.SetKeyName(18, "help.ico");
            imageList2.Images.SetKeyName(19, "helpdoc.ico");
            imageList2.Images.SetKeyName(20, "homenet.ico");
            imageList2.Images.SetKeyName(21, "hotplug.ico");
            imageList2.Images.SetKeyName(22, "ICS client.ico");
            imageList2.Images.SetKeyName(23, "ICS host.ico");
            imageList2.Images.SetKeyName(24, "idr_dll.ico");
            imageList2.Images.SetKeyName(25, "internetconnection.ico");
            imageList2.Images.SetKeyName(26, "IPML.ICO");
            imageList2.Images.SetKeyName(27, "keys.ico");
            imageList2.Images.SetKeyName(28, "lan disconnect.ico");
            imageList2.Images.SetKeyName(29, "mail.ico");
            imageList2.Images.SetKeyName(30, "mp3device.ico");
            imageList2.Images.SetKeyName(31, "netfol.ico");
            imageList2.Images.SetKeyName(32, "newfolder.ico");
            imageList2.Images.SetKeyName(33, "Note.ico");
            imageList2.Images.SetKeyName(34, "otheroptions.ico");
            imageList2.Images.SetKeyName(35, "pda.ico");
            imageList2.Images.SetKeyName(36, "printer.ico");
            imageList2.Images.SetKeyName(37, "propertiesORoptions.ico");
            imageList2.Images.SetKeyName(38, "rc_bitmap.ico");
            imageList2.Images.SetKeyName(39, "scanner.ico");
            imageList2.Images.SetKeyName(40, "security.ico");
            imageList2.Images.SetKeyName(41, "sharedocuments.ico");
            imageList2.Images.SetKeyName(42, "sound.ico");
            imageList2.Images.SetKeyName(43, "textdoc.ico");
            imageList2.Images.SetKeyName(44, "user.ico");
            imageList2.Images.SetKeyName(45, "users.ico");
            imageList2.Images.SetKeyName(46, "video.ico");
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "큰 아이콘 보기", "작은 아이콘 보기", "목록 보기", "타일 보기", "자세히 보기" });
            comboBox1.Location = new Point(318, 37);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 6;
            comboBox1.Text = "보기";
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 255);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 7;
            label1.Text = "보기";
            // 
            // treeView1
            // 
            treeView1.ImageIndex = 0;
            treeView1.ImageList = imageList2;
            treeView1.Location = new Point(494, 37);
            treeView1.Name = "treeView1";
            treeNode1.ImageIndex = 25;
            treeNode1.Name = "노드1";
            treeNode1.Text = "바탕화면";
            treeNode2.ImageIndex = 2;
            treeNode2.Name = "노드2";
            treeNode2.Text = "다운로드";
            treeNode3.ImageIndex = 2;
            treeNode3.Name = "노드3";
            treeNode3.Text = "C\\";
            treeNode4.ImageIndex = 2;
            treeNode4.Name = "노드4";
            treeNode4.Text = "D\\";
            treeNode5.ImageIndex = 22;
            treeNode5.Name = "노드0";
            treeNode5.SelectedImageIndex = 40;
            treeNode5.Text = "내 컴퓨터";
            treeView1.Nodes.AddRange(new TreeNode[] { treeNode5 });
            treeView1.SelectedImageIndex = 0;
            treeView1.Size = new Size(162, 262);
            treeView1.TabIndex = 8;
            // 
            // button1
            // 
            button1.Location = new Point(680, 80);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 9;
            button1.Text = "노드 삽입";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(680, 109);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 10;
            button2.Text = "노드 삭제";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(671, 37);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(91, 23);
            textBox1.TabIndex = 11;
            // 
            // domainUpDown1
            // 
            domainUpDown1.Items.Add("논리회로");
            domainUpDown1.Items.Add("컴퓨터구조");
            domainUpDown1.Items.Add("운영체제");
            domainUpDown1.Items.Add("데이터베이스");
            domainUpDown1.Items.Add("알고리즘");
            domainUpDown1.Items.Add("정보통신");
            domainUpDown1.Location = new Point(671, 184);
            domainUpDown1.Name = "domainUpDown1";
            domainUpDown1.Size = new Size(120, 23);
            domainUpDown1.TabIndex = 12;
            domainUpDown1.Text = "교과목";
            domainUpDown1.Wrap = true;
            // 
            // button3
            // 
            button3.Location = new Point(671, 227);
            button3.Name = "button3";
            button3.Size = new Size(91, 23);
            button3.TabIndex = 13;
            button3.Text = "아이템 추가";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(893, 38);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(151, 23);
            numericUpDown1.TabIndex = 14;
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(874, 103);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 15;
            label2.Text = "log10";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(874, 133);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 16;
            label3.Text = "Pow( .2)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(874, 162);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 17;
            label4.Text = "SQRT";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(929, 101);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(115, 23);
            textBox2.TabIndex = 18;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(929, 130);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(115, 23);
            textBox3.TabIndex = 19;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(929, 159);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(115, 23);
            textBox4.TabIndex = 20;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(893, 227);
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(216, 45);
            trackBar1.TabIndex = 21;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 250;
            timer1.Tick += timer1_Tick;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BorderStyle = BorderStyle.FixedSingle;
            label5.Font = new Font("맑은 고딕", 80.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(494, 312);
            label5.Name = "label5";
            label5.Size = new Size(138, 144);
            label5.TabIndex = 22;
            label5.Text = "  ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BorderStyle = BorderStyle.FixedSingle;
            label6.Font = new Font("맑은 고딕", 80.25F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(638, 312);
            label6.Name = "label6";
            label6.Size = new Size(138, 144);
            label6.TabIndex = 23;
            label6.Text = "  ";
            // 
            // _11장
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1157, 581);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(trackBar1);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(numericUpDown1);
            Controls.Add(button3);
            Controls.Add(domainUpDown1);
            Controls.Add(textBox1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(treeView1);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(radioButton5);
            Controls.Add(radioButton4);
            Controls.Add(radioButton3);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(listView1);
            Name = "_11장";
            Text = "_11장";
            Load += _11장_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ImageList imageList3;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
        private RadioButton radioButton5;
        private ImageList imageList1;
        private ImageList imageList2;
        private ComboBox comboBox1;
        private Label label1;
        private TreeView treeView1;
        private Button button1;
        private Button button2;
        private TextBox textBox1;
        private DomainUpDown domainUpDown1;
        private Button button3;
        private NumericUpDown numericUpDown1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TrackBar trackBar1;
        private System.Windows.Forms.Timer timer1;
        private Label label5;
        private Label label6;
    }
}