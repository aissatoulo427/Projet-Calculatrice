namespace Calculatrice
{
    partial class Calculatri
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox displayTextBox;
        private System.Windows.Forms.TableLayoutPanel buttonPanel;

        private void InitializeComponent()
        {
            displayTextBox = new TextBox();
            buttonPanel = new TableLayoutPanel();
            neuf = new Button();
            huit = new Button();
            sept = new Button();
            Addition = new Button();
            soustraction = new Button();
            multilication = new Button();
            division = new Button();
            egale = new Button();
            quatre = new Button();
            un = new Button();
            supprimer = new Button();
            virgule = new Button();
            cinq = new Button();
            deux = new Button();
            signe = new Button();
            quitter = new Button();
            six = new Button();
            trois = new Button();
            zero = new Button();
            Pourcentage = new Button();
            buttonPanel.SuspendLayout();
            SuspendLayout();
            // 
            // displayTextBox
            // 
            displayTextBox.BackColor = Color.FromArgb(30, 30, 30);
            displayTextBox.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            displayTextBox.ForeColor = Color.White;
            displayTextBox.Location = new Point(10, 15);
            displayTextBox.Name = "displayTextBox";
            displayTextBox.ReadOnly = true;
            displayTextBox.Size = new Size(355, 65);
            displayTextBox.TabIndex = 0;
            displayTextBox.Text = "0";
            displayTextBox.TextAlign = HorizontalAlignment.Right;
            displayTextBox.BorderStyle = BorderStyle.None;
            displayTextBox.Margin = new Padding(5);
            // 
            // buttonPanel
            // 
            buttonPanel.BackColor = Color.FromArgb(45, 45, 45);
            buttonPanel.ColumnCount = 4;
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            buttonPanel.Padding = new Padding(8);
            buttonPanel.ColumnStyles[0].Width = 25F;
            buttonPanel.ColumnStyles[1].Width = 25F;
            buttonPanel.ColumnStyles[2].Width = 25F;
            buttonPanel.ColumnStyles[3].Width = 25F;
            // Row 0: x  ac  %  /
            buttonPanel.Controls.Add(supprimer, 0, 0);    // x (Clear)
            buttonPanel.Controls.Add(quitter, 1, 0);      // ac (Quit)
            buttonPanel.Controls.Add(Pourcentage, 2, 0);  // %
            buttonPanel.Controls.Add(division, 3, 0);     // /

            // Row 1: 7  8  9  x (multiplication)
            buttonPanel.Controls.Add(sept, 0, 1);         // 7
            buttonPanel.Controls.Add(huit, 1, 1);         // 8
            buttonPanel.Controls.Add(neuf, 2, 1);         // 9
            buttonPanel.Controls.Add(multilication, 3, 1); // x (*)

            // Row 2: 4  5  6  -
            buttonPanel.Controls.Add(quatre, 0, 2);       // 4
            buttonPanel.Controls.Add(cinq, 1, 2);         // 5
            buttonPanel.Controls.Add(six, 2, 2);          // 6
            buttonPanel.Controls.Add(soustraction, 3, 2); // -

            // Row 3: 1  2  3  +
            buttonPanel.Controls.Add(un, 0, 3);           // 1
            buttonPanel.Controls.Add(deux, 1, 3);         // 2
            buttonPanel.Controls.Add(trois, 2, 3);        // 3
            buttonPanel.Controls.Add(Addition, 3, 3);     // +

            // Row 4: +/-  0  ,  =
            buttonPanel.Controls.Add(signe, 0, 4);        // +/-
            buttonPanel.Controls.Add(zero, 1, 4);         // 0
            buttonPanel.Controls.Add(virgule, 2, 4);      // ,
            buttonPanel.Controls.Add(egale, 3, 4);        // =
            buttonPanel.Location = new Point(10, 95);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.RowCount = 5;
            buttonPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            buttonPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            buttonPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            buttonPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            buttonPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            buttonPanel.Size = new Size(355, 410);
            buttonPanel.TabIndex = 1;
            //buttonPanel.Paint += buttonPanel_Paint;
            // 
            // neuf
            // 
            neuf.Location = new Point(3, 3);
            neuf.Name = "neuf";
            neuf.Size = new Size(75, 70);
            neuf.TabIndex = 0;
            neuf.Text = "9";
            neuf.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            neuf.BackColor = Color.FromArgb(60, 60, 60);
            neuf.ForeColor = Color.White;
            neuf.FlatStyle = FlatStyle.Flat;
            neuf.FlatAppearance.BorderSize = 0;
            neuf.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 80, 80);
            neuf.UseVisualStyleBackColor = false;
            neuf.Click += button1_Click;
            // 
            // huit
            // 
            huit.Location = new Point(88, 3);
            huit.Name = "huit";
            huit.Size = new Size(75, 70);
            huit.TabIndex = 1;
            huit.Text = "8";
            huit.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            huit.BackColor = Color.FromArgb(60, 60, 60);
            huit.ForeColor = Color.White;
            huit.FlatStyle = FlatStyle.Flat;
            huit.FlatAppearance.BorderSize = 0;
            huit.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 80, 80);
            huit.UseVisualStyleBackColor = false;
            huit.Click += button2_Click;
            // 
            // sept
            // 
            sept.Location = new Point(173, 3);
            sept.Name = "sept";
            sept.Size = new Size(75, 70);
            sept.TabIndex = 2;
            sept.Text = "7";
            sept.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            sept.BackColor = Color.FromArgb(60, 60, 60);
            sept.ForeColor = Color.White;
            sept.FlatStyle = FlatStyle.Flat;
            sept.FlatAppearance.BorderSize = 0;
            sept.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 80, 80);
            sept.UseVisualStyleBackColor = false;
            sept.Click += button3_Click;
            // 
            // Addition
            // 
            Addition.BackColor = Color.LightSalmon;
            Addition.Location = new Point(258, 3);
            Addition.Name = "Addition";
            Addition.Size = new Size(79, 74);
            Addition.TabIndex = 3;
            Addition.Text = "+";
            Addition.UseVisualStyleBackColor = false;
            Addition.Click += button4_Click;
            // 
            // soustraction
            // 
            soustraction.BackColor = Color.LightSalmon;
            soustraction.Location = new Point(258, 83);
            soustraction.Name = "soustraction";
            soustraction.Size = new Size(79, 74);
            soustraction.TabIndex = 4;
            soustraction.Text = "-";
            soustraction.UseVisualStyleBackColor = false;
            soustraction.Click += button5_Click;
            // 
            // multilication
            // 
            multilication.BackColor = Color.LightSalmon;
            multilication.Location = new Point(258, 163);
            multilication.Name = "multilication";
            multilication.Size = new Size(79, 74);
            multilication.TabIndex = 5;
            multilication.Text = "*";
            multilication.UseVisualStyleBackColor = false;
            multilication.Click += button6_Click;
            // 
            // division
            // 
            division.BackColor = Color.LightSalmon;
            division.Location = new Point(258, 243);
            division.Name = "division";
            division.Size = new Size(79, 74);
            division.TabIndex = 6;
            division.Text = "/";
            division.UseVisualStyleBackColor = false;
            division.Click += button7_Click;
            // 
            // egale
            // 
            egale.BackColor = Color.LightSalmon;
            egale.Location = new Point(258, 323);
            egale.Name = "egale";
            egale.Size = new Size(79, 76);
            egale.TabIndex = 7;
            egale.Text = "=";
            egale.UseVisualStyleBackColor = false;
            egale.Click += button8_Click;
            // 
            // quatre
            // 
            quatre.BackColor = SystemColors.ControlLight;
            quatre.Location = new Point(173, 83);
            quatre.Name = "quatre";
            quatre.Size = new Size(79, 72);
            quatre.TabIndex = 8;
            quatre.Text = "4";
            quatre.UseVisualStyleBackColor = false;
            quatre.Click += button9_Click;
            
            // 
            // un
            // 
            un.Location = new Point(173, 163);
            un.Name = "un";
            un.Size = new Size(79, 74);
            un.TabIndex = 9;
            un.Text = "1";
            un.UseVisualStyleBackColor = true;
            un.Click += button10_Click;
            // 
            // supprimer
            // 
            supprimer.Location = new Point(173, 243);
            supprimer.Name = "supprimer";
            supprimer.Size = new Size(79, 74);
            supprimer.TabIndex = 10;
            supprimer.Text = "C";
            supprimer.UseVisualStyleBackColor = true;
            supprimer.Click += button11_Click;
            // 
            // virgule
            // 
            virgule.Location = new Point(173, 323);
            virgule.Name = "virgule";
            virgule.Size = new Size(79, 76);
            virgule.TabIndex = 11;
            virgule.Text = ",";
            virgule.UseVisualStyleBackColor = true;
            virgule.Click += button12_Click;
            // 
            // cinq
            // 
            cinq.Location = new Point(88, 83);
            cinq.Name = "cinq";
            cinq.Size = new Size(79, 72);
            cinq.TabIndex = 12;
            cinq.Text = "5";
            cinq.UseVisualStyleBackColor = true;
            cinq.Click += button13_Click;
            // 
            // deux
            // 
            deux.Location = new Point(88, 163);
            deux.Name = "deux";
            deux.Size = new Size(79, 74);
            deux.TabIndex = 13;
            deux.Text = "2";
            deux.UseVisualStyleBackColor = true;
            deux.Click += button14_Click;
            
            // 
            // signe
            // 
            signe.Location = new Point(88, 243);
            signe.Name = "signe";
            signe.Size = new Size(79, 72);
            signe.TabIndex = 14;
            signe.Text = "+/-";
            signe.UseVisualStyleBackColor = true;
            signe.Click += button15_Click;
            // 
            // quitter
            // 
            quitter.Location = new Point(3, 323);
            quitter.Name = "quitter";
            quitter.Size = new Size(79, 76);
            quitter.TabIndex = 15;
            quitter.Text = "AC";
            quitter.UseVisualStyleBackColor = true;
            quitter.Click += button16_Click;
            // 
            // six
            // 
            six.Location = new Point(3, 83);
            six.Name = "six";
            six.Size = new Size(79, 72);
            six.TabIndex = 16;
            six.Text = "6";
            six.UseVisualStyleBackColor = true;
            six.Click += button17_Click;
            // 
            // trois
            // 
            trois.Location = new Point(3, 163);
            trois.Name = "trois";
            trois.Size = new Size(79, 72);
            trois.TabIndex = 17;
            trois.Text = "3";
            trois.UseVisualStyleBackColor = true;
            trois.Click += button18_Click;
            // 
            // zero
            // 
            zero.Location = new Point(3, 243);
            zero.Name = "zero";
            zero.Size = new Size(79, 74);
            zero.TabIndex = 18;
            zero.Text = "0";
            zero.UseVisualStyleBackColor = true;
            zero.Click += button19_Click;
            // 
            // Pourcentage
            // 
            Pourcentage.Location = new Point(88, 323);
            Pourcentage.Name = "Pourcentage";
            Pourcentage.Size = new Size(79, 76);
            Pourcentage.TabIndex = 19;
            Pourcentage.Text = "%";
            Pourcentage.UseVisualStyleBackColor = true;
            Pourcentage.Click += button20_Click;

            // Appliquer les styles
            StyleNumberButton(neuf);
            StyleNumberButton(huit);
            StyleNumberButton(sept);
            StyleNumberButton(quatre);
            StyleNumberButton(cinq);
            StyleNumberButton(six);
            StyleNumberButton(un);
            StyleNumberButton(deux);
            StyleNumberButton(trois);
            StyleNumberButton(zero);

            StyleOperatorButton(Addition);
            StyleOperatorButton(soustraction);
            StyleOperatorButton(multilication);
            StyleOperatorButton(division);
            StyleOperatorButton(egale);

            StyleFunctionButton(supprimer);
            StyleFunctionButton(quitter);
            StyleFunctionButton(Pourcentage);
            StyleFunctionButton(virgule);
            StyleFunctionButton(signe);
            // 
            // Calculatri
            // 
            ClientSize = new Size(375, 520);
            BackColor = Color.FromArgb(35, 35, 35);
            Controls.Add(displayTextBox);
            Controls.Add(buttonPanel);
            Name = "Calculatri";
            Text = "Calculatrice";
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            buttonPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private void Quitter_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private Button neuf;
        private Button huit;
        private Button sept;
        private Button Addition;
        private Button soustraction;
        private Button multilication;
        private Button division;
        private Button egale;
        private Button quatre;
        private Button un;
        private Button supprimer;
        private Button virgule;
        private Button cinq;
        private Button deux;
        private Button signe;
        private Button quitter;
        private Button six;
        private Button trois;
        private Button zero;
        private Button Pourcentage;

        private void StyleNumberButton(Button btn)
        {
            btn.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btn.BackColor = Color.FromArgb(60, 60, 60);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 80, 80);
            btn.UseVisualStyleBackColor = false;
        }

        private void StyleOperatorButton(Button btn)
        {
            btn.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btn.BackColor = Color.FromArgb(255, 107, 53);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 140, 80);
            btn.UseVisualStyleBackColor = false;
        }

        private void StyleFunctionButton(Button btn)
        {
            btn.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btn.BackColor = Color.FromArgb(100, 100, 100);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 120, 120);
            btn.UseVisualStyleBackColor = false;
        }
    }
}

