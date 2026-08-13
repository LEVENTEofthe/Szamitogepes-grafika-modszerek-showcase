namespace Vetites_3D
{
    partial class Form3D
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            kepernyo = new PictureBox();
            AddingNewPont = new Button();
            NewPontX = new NumericUpDown();
            NewPontY = new NumericUpDown();
            NewPontZ = new NumericUpDown();
            KijeloltOsszekotes = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            TeglatestGomb = new Button();
            TetrahedronGomb = new Button();
            PontKoordinataLabel = new Label();
            PiramisGomb = new Button();
            doltesEloreBtn = new Button();
            doltesHatraBtn = new Button();
            ForogJobbraBtn = new Button();
            forogBalraBtn = new Button();
            panel1 = new Panel();
            pontfelvetel = new Label();
            panel2 = new Panel();
            hatraBtn = new Button();
            jobbraBtn = new Button();
            balraBtn = new Button();
            eloreBtn = new Button();
            leBtn = new Button();
            felBtn = new Button();
            label4 = new Label();
            label7 = new Label();
            panel3 = new Panel();
            label5 = new Label();
            panel4 = new Panel();
            label6 = new Label();
            kameraAlaphelyzetbeBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)kepernyo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NewPontX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NewPontY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NewPontZ).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // kepernyo
            // 
            kepernyo.BackColor = SystemColors.Control;
            kepernyo.Location = new Point(4, 3);
            kepernyo.Name = "kepernyo";
            kepernyo.Size = new Size(694, 702);
            kepernyo.TabIndex = 0;
            kepernyo.TabStop = false;
            kepernyo.MouseClick += kepernyo_MouseClick;
            // 
            // AddingNewPont
            // 
            AddingNewPont.Location = new Point(10, 140);
            AddingNewPont.Name = "AddingNewPont";
            AddingNewPont.Size = new Size(129, 29);
            AddingNewPont.TabIndex = 1;
            AddingNewPont.Text = "Új pont felvétele";
            AddingNewPont.UseVisualStyleBackColor = true;
            AddingNewPont.Click += pontfelvetel_Click;
            // 
            // NewPontX
            // 
            NewPontX.Location = new Point(55, 41);
            NewPontX.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            NewPontX.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            NewPontX.Name = "NewPontX";
            NewPontX.Size = new Size(67, 27);
            NewPontX.TabIndex = 2;
            NewPontX.Enter += NewPontX_Enter;
            // 
            // NewPontY
            // 
            NewPontY.Location = new Point(55, 74);
            NewPontY.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            NewPontY.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            NewPontY.Name = "NewPontY";
            NewPontY.Size = new Size(67, 27);
            NewPontY.TabIndex = 3;
            NewPontY.Enter += NewPontY_Enter;
            // 
            // NewPontZ
            // 
            NewPontZ.Location = new Point(55, 107);
            NewPontZ.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            NewPontZ.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            NewPontZ.Name = "NewPontZ";
            NewPontZ.Size = new Size(67, 27);
            NewPontZ.TabIndex = 4;
            NewPontZ.Enter += NewPontZ_Enter;
            // 
            // KijeloltOsszekotes
            // 
            KijeloltOsszekotes.Location = new Point(712, 567);
            KijeloltOsszekotes.Name = "KijeloltOsszekotes";
            KijeloltOsszekotes.Size = new Size(129, 51);
            KijeloltOsszekotes.TabIndex = 5;
            KijeloltOsszekotes.Text = "Kijelölt pontok összekötése";
            KijeloltOsszekotes.UseVisualStyleBackColor = true;
            KijeloltOsszekotes.Click += kijeloltOsszekotes_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 43);
            label1.Name = "label1";
            label1.Size = new Size(18, 20);
            label1.TabIndex = 6;
            label1.Text = "X";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 76);
            label2.Name = "label2";
            label2.Size = new Size(17, 20);
            label2.TabIndex = 7;
            label2.Text = "Y";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 109);
            label3.Name = "label3";
            label3.Size = new Size(18, 20);
            label3.TabIndex = 8;
            label3.Text = "Z";
            // 
            // TeglatestGomb
            // 
            TeglatestGomb.Location = new Point(22, 43);
            TeglatestGomb.Name = "TeglatestGomb";
            TeglatestGomb.Size = new Size(102, 29);
            TeglatestGomb.TabIndex = 9;
            TeglatestGomb.Text = "Téglatest";
            TeglatestGomb.UseVisualStyleBackColor = true;
            TeglatestGomb.Click += teglatestGomb_Click;
            // 
            // TetrahedronGomb
            // 
            TetrahedronGomb.Location = new Point(22, 78);
            TetrahedronGomb.Name = "TetrahedronGomb";
            TetrahedronGomb.Size = new Size(102, 29);
            TetrahedronGomb.TabIndex = 10;
            TetrahedronGomb.Text = "Tetrahedron";
            TetrahedronGomb.UseVisualStyleBackColor = true;
            TetrahedronGomb.Click += tetrahedronGomb_Click;
            // 
            // PontKoordinataLabel
            // 
            PontKoordinataLabel.AutoSize = true;
            PontKoordinataLabel.Location = new Point(704, 685);
            PontKoordinataLabel.Name = "PontKoordinataLabel";
            PontKoordinataLabel.Size = new Size(90, 20);
            PontKoordinataLabel.TabIndex = 11;
            PontKoordinataLabel.Text = "Koordináták";
            // 
            // PiramisGomb
            // 
            PiramisGomb.Location = new Point(22, 113);
            PiramisGomb.Name = "PiramisGomb";
            PiramisGomb.Size = new Size(102, 29);
            PiramisGomb.TabIndex = 12;
            PiramisGomb.Text = "Piramis";
            PiramisGomb.UseVisualStyleBackColor = true;
            PiramisGomb.Click += piramisGomb_Click;
            // 
            // doltesEloreBtn
            // 
            doltesEloreBtn.Location = new Point(110, 41);
            doltesEloreBtn.Name = "doltesEloreBtn";
            doltesEloreBtn.Size = new Size(94, 29);
            doltesEloreBtn.TabIndex = 13;
            doltesEloreBtn.Text = "Előre";
            doltesEloreBtn.UseVisualStyleBackColor = true;
            doltesEloreBtn.Click += doltesEloreBtn_Click;
            // 
            // doltesHatraBtn
            // 
            doltesHatraBtn.Location = new Point(110, 76);
            doltesHatraBtn.Name = "doltesHatraBtn";
            doltesHatraBtn.Size = new Size(94, 29);
            doltesHatraBtn.TabIndex = 14;
            doltesHatraBtn.Text = "Hátra";
            doltesHatraBtn.UseVisualStyleBackColor = true;
            doltesHatraBtn.Click += doltesHatraBtn_Click;
            // 
            // ForogJobbraBtn
            // 
            ForogJobbraBtn.Location = new Point(210, 57);
            ForogJobbraBtn.Name = "ForogJobbraBtn";
            ForogJobbraBtn.Size = new Size(94, 29);
            ForogJobbraBtn.TabIndex = 15;
            ForogJobbraBtn.Text = "Jobbra";
            ForogJobbraBtn.UseVisualStyleBackColor = true;
            ForogJobbraBtn.Click += forogJobbraBtn_Click;
            // 
            // forogBalraBtn
            // 
            forogBalraBtn.Location = new Point(10, 57);
            forogBalraBtn.Name = "forogBalraBtn";
            forogBalraBtn.Size = new Size(94, 29);
            forogBalraBtn.TabIndex = 16;
            forogBalraBtn.Text = "Balra";
            forogBalraBtn.UseVisualStyleBackColor = true;
            forogBalraBtn.Click += forogBalraBtn_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientInactiveCaption;
            panel1.Controls.Add(pontfelvetel);
            panel1.Controls.Add(NewPontX);
            panel1.Controls.Add(AddingNewPont);
            panel1.Controls.Add(NewPontY);
            panel1.Controls.Add(NewPontZ);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(712, 379);
            panel1.Name = "panel1";
            panel1.Size = new Size(150, 182);
            panel1.TabIndex = 17;
            // 
            // pontfelvetel
            // 
            pontfelvetel.AutoSize = true;
            pontfelvetel.Location = new Point(31, 9);
            pontfelvetel.Name = "pontfelvetel";
            pontfelvetel.Size = new Size(91, 20);
            pontfelvetel.TabIndex = 0;
            pontfelvetel.Text = "Pont felvétel";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.GradientInactiveCaption;
            panel2.Controls.Add(hatraBtn);
            panel2.Controls.Add(jobbraBtn);
            panel2.Controls.Add(balraBtn);
            panel2.Controls.Add(eloreBtn);
            panel2.Controls.Add(leBtn);
            panel2.Controls.Add(felBtn);
            panel2.Controls.Add(label4);
            panel2.Location = new Point(712, 50);
            panel2.Name = "panel2";
            panel2.Size = new Size(313, 145);
            panel2.TabIndex = 18;
            // 
            // hatraBtn
            // 
            hatraBtn.Location = new Point(56, 104);
            hatraBtn.Name = "hatraBtn";
            hatraBtn.Size = new Size(94, 29);
            hatraBtn.TabIndex = 6;
            hatraBtn.Text = "Hátra";
            hatraBtn.UseVisualStyleBackColor = true;
            hatraBtn.Click += hatraBtn_Click;
            // 
            // jobbraBtn
            // 
            jobbraBtn.Location = new Point(115, 69);
            jobbraBtn.Name = "jobbraBtn";
            jobbraBtn.Size = new Size(94, 29);
            jobbraBtn.TabIndex = 4;
            jobbraBtn.Text = "Jobbra";
            jobbraBtn.UseVisualStyleBackColor = true;
            jobbraBtn.Click += jobbraBtn_Click;
            // 
            // balraBtn
            // 
            balraBtn.Location = new Point(7, 69);
            balraBtn.Name = "balraBtn";
            balraBtn.Size = new Size(94, 29);
            balraBtn.TabIndex = 3;
            balraBtn.Text = "Balra";
            balraBtn.UseVisualStyleBackColor = true;
            balraBtn.Click += balraBtn_Click;
            // 
            // eloreBtn
            // 
            eloreBtn.Location = new Point(56, 34);
            eloreBtn.Name = "eloreBtn";
            eloreBtn.Size = new Size(94, 29);
            eloreBtn.TabIndex = 5;
            eloreBtn.Text = "Előre";
            eloreBtn.UseVisualStyleBackColor = true;
            eloreBtn.Click += eloreBtn_Click;
            // 
            // leBtn
            // 
            leBtn.Location = new Point(210, 104);
            leBtn.Name = "leBtn";
            leBtn.Size = new Size(94, 29);
            leBtn.TabIndex = 2;
            leBtn.Text = "Le";
            leBtn.UseVisualStyleBackColor = true;
            leBtn.Click += leBtn_Click;
            // 
            // felBtn
            // 
            felBtn.Location = new Point(210, 34);
            felBtn.Name = "felBtn";
            felBtn.Size = new Size(94, 29);
            felBtn.TabIndex = 1;
            felBtn.Text = "Fel";
            felBtn.UseVisualStyleBackColor = true;
            felBtn.Click += felBtn_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(95, 11);
            label4.Name = "label4";
            label4.Size = new Size(125, 20);
            label4.TabIndex = 0;
            label4.Text = "Kamera mozdítás";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(732, 7);
            label7.Name = "label7";
            label7.Size = new Size(274, 40);
            label7.TabIndex = 7;
            label7.Text = "Tipp: Használhatja a numpadot és irány \r\nbillentyűket is a kamera irányítására";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.GradientInactiveCaption;
            panel3.Controls.Add(label5);
            panel3.Controls.Add(forogBalraBtn);
            panel3.Controls.Add(doltesEloreBtn);
            panel3.Controls.Add(doltesHatraBtn);
            panel3.Controls.Add(ForogJobbraBtn);
            panel3.Location = new Point(712, 201);
            panel3.Name = "panel3";
            panel3.Size = new Size(313, 115);
            panel3.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(75, 9);
            label5.Name = "label5";
            label5.Size = new Size(167, 20);
            label5.TabIndex = 0;
            label5.Text = "Kamera forgatás, dőltés";
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.GradientInactiveCaption;
            panel4.Controls.Add(label6);
            panel4.Controls.Add(TeglatestGomb);
            panel4.Controls.Add(TetrahedronGomb);
            panel4.Controls.Add(PiramisGomb);
            panel4.Location = new Point(868, 379);
            panel4.Name = "panel4";
            panel4.Size = new Size(157, 182);
            panel4.TabIndex = 20;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 9);
            label6.Name = "label6";
            label6.Size = new Size(155, 20);
            label6.TabIndex = 0;
            label6.Text = "Alakzatok kipróbálása";
            // 
            // kameraAlaphelyzetbeBtn
            // 
            kameraAlaphelyzetbeBtn.Font = new Font("Segoe UI", 7F);
            kameraAlaphelyzetbeBtn.Location = new Point(712, 322);
            kameraAlaphelyzetbeBtn.Name = "kameraAlaphelyzetbeBtn";
            kameraAlaphelyzetbeBtn.Size = new Size(129, 52);
            kameraAlaphelyzetbeBtn.TabIndex = 21;
            kameraAlaphelyzetbeBtn.Text = "Kamera alaphelyzetbe állítása";
            kameraAlaphelyzetbeBtn.UseVisualStyleBackColor = true;
            kameraAlaphelyzetbeBtn.Click += kameraAlaphelyzetbeBtn_Click;
            // 
            // Form3D
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1037, 717);
            Controls.Add(kameraAlaphelyzetbeBtn);
            Controls.Add(label7);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(PontKoordinataLabel);
            Controls.Add(KijeloltOsszekotes);
            Controls.Add(kepernyo);
            Name = "Form3D";
            Text = "Form1";
            KeyDown += Form3D_KeyDown;
            ((System.ComponentModel.ISupportInitialize)kepernyo).EndInit();
            ((System.ComponentModel.ISupportInitialize)NewPontX).EndInit();
            ((System.ComponentModel.ISupportInitialize)NewPontY).EndInit();
            ((System.ComponentModel.ISupportInitialize)NewPontZ).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox kepernyo;
        private Button AddingNewPont;
        private NumericUpDown NewPontX;
        private NumericUpDown NewPontY;
        private NumericUpDown NewPontZ;
        private Button KijeloltOsszekotes;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button TeglatestGomb;
        private Button TetrahedronGomb;
        private Label PontKoordinataLabel;
        private Button PiramisGomb;
        private Button doltesEloreBtn;
        private Button doltesHatraBtn;
        private Button ForogJobbraBtn;
        private Button forogBalraBtn;
        private Panel panel1;
        private Label pontfelvetel;
        private Panel panel2;
        private Button hatraBtn;
        private Button eloreBtn;
        private Button jobbraBtn;
        private Button balraBtn;
        private Button leBtn;
        private Button felBtn;
        private Label label4;
        private Panel panel3;
        private Label label5;
        private Panel panel4;
        private Label label6;
        private Label label7;
        private Button kameraAlaphelyzetbeBtn;
    }
}
