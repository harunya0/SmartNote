namespace SmartNote
{
    partial class Form1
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
            txtTitle = new TextBox();
            label1 = new Label();
            listNotes = new ListBox();
            txtContents = new TextBox();
            btnNew = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(47, 12);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(570, 23);
            txtTitle.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(29, 15);
            label1.TabIndex = 1;
            label1.Text = "Title";
            // 
            // listNotes
            // 
            listNotes.FormattingEnabled = true;
            listNotes.ItemHeight = 15;
            listNotes.Location = new Point(12, 58);
            listNotes.Name = "listNotes";
            listNotes.Size = new Size(224, 634);
            listNotes.TabIndex = 2;
            listNotes.SelectedIndexChanged += listNotes_SelectedIndexChanged;
            // 
            // txtContents
            // 
            txtContents.Location = new Point(258, 58);
            txtContents.Multiline = true;
            txtContents.Name = "txtContents";
            txtContents.Size = new Size(860, 634);
            txtContents.TabIndex = 3;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(119, 707);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(101, 60);
            btnNew.TabIndex = 4;
            btnNew.Text = "作成";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(497, 707);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(101, 60);
            btnSave.TabIndex = 5;
            btnSave.Text = "保存";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(855, 707);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(101, 60);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "削除";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1130, 779);
            Controls.Add(btnDelete);
            Controls.Add(btnSave);
            Controls.Add(btnNew);
            Controls.Add(txtContents);
            Controls.Add(listNotes);
            Controls.Add(label1);
            Controls.Add(txtTitle);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTitle;
        private Label label1;
        private ListBox listNotes;
        private TextBox txtContents;
        private Button btnNew;
        private Button btnSave;
        private Button btnDelete;
    }
}
