using System.ComponentModel;

namespace GraphicOFM;

partial class FormReplace
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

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
        labelDestionation = new System.Windows.Forms.Label();
        listViewDirectories = new System.Windows.Forms.ListView();
        textBoxDir = new System.Windows.Forms.TextBox();
        buttonCancel = new System.Windows.Forms.Button();
        buttonReplace = new System.Windows.Forms.Button();
        buttonBack = new System.Windows.Forms.Button();
        SuspendLayout();
        // 
        // labelDestionation
        // 
        labelDestionation.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        labelDestionation.Location = new System.Drawing.Point(11, 9);
        labelDestionation.Name = "labelDestionation";
        labelDestionation.Size = new System.Drawing.Size(185, 30);
        labelDestionation.TabIndex = 0;
        labelDestionation.Text = "Choose Destination";
        // 
        // listViewDirectories
        // 
        listViewDirectories.Alignment = System.Windows.Forms.ListViewAlignment.Left;
        listViewDirectories.Location = new System.Drawing.Point(11, 75);
        listViewDirectories.Name = "listViewDirectories";
        listViewDirectories.Size = new System.Drawing.Size(271, 335);
        listViewDirectories.TabIndex = 1;
        listViewDirectories.UseCompatibleStateImageBehavior = false;
        listViewDirectories.View = System.Windows.Forms.View.List;
        listViewDirectories.ItemActivate += listViewDirectories_ItemActivate;
        // 
        // textBoxDir
        // 
        textBoxDir.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBoxDir.Location = new System.Drawing.Point(11, 42);
        textBoxDir.Name = "textBoxDir";
        textBoxDir.Size = new System.Drawing.Size(271, 27);
        textBoxDir.TabIndex = 2;
        // 
        // buttonCancel
        // 
        buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
        buttonCancel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        buttonCancel.Location = new System.Drawing.Point(202, 419);
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Size = new System.Drawing.Size(80, 42);
        buttonCancel.TabIndex = 3;
        buttonCancel.Text = "Cancel";
        buttonCancel.UseVisualStyleBackColor = true;
        buttonCancel.Click += buttonCancel_Click;
        // 
        // buttonReplace
        // 
        buttonReplace.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
        buttonReplace.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        buttonReplace.Location = new System.Drawing.Point(12, 419);
        buttonReplace.Name = "buttonReplace";
        buttonReplace.Size = new System.Drawing.Size(80, 42);
        buttonReplace.TabIndex = 4;
        buttonReplace.Text = "Replace";
        buttonReplace.UseVisualStyleBackColor = true;
        buttonReplace.Click += buttonReplace_Click;
        // 
        // buttonBack
        // 
        buttonBack.Image = global::GraphicOFM.Properties.Resources.ButtonMovePrev;
        buttonBack.Location = new System.Drawing.Point(190, 12);
        buttonBack.Name = "buttonBack";
        buttonBack.Size = new System.Drawing.Size(27, 23);
        buttonBack.TabIndex = 5;
        buttonBack.UseVisualStyleBackColor = true;
        buttonBack.Click += buttonBack_Click;
        // 
        // FormReplace
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(294, 471);
        Controls.Add(buttonBack);
        Controls.Add(buttonReplace);
        Controls.Add(buttonCancel);
        Controls.Add(textBoxDir);
        Controls.Add(listViewDirectories);
        Controls.Add(labelDestionation);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Replace to";
        Load += FormReplace_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Button buttonBack;

    private System.Windows.Forms.Button buttonCancel;
    private System.Windows.Forms.Button buttonReplace;

    private System.Windows.Forms.TextBox textBoxDir;

    private System.Windows.Forms.ListView listViewDirectories;

    private System.Windows.Forms.Label labelDestionation;

    #endregion
}
