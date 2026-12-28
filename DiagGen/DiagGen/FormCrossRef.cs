using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace DiagGen;

[DesignerGenerated]
public class FormCrossRef : Form
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("gpCrossRef")]
	private GroupBox _gpCrossRef;

	[CompilerGenerated]
	[AccessedThroughProperty("rbCrossRefNo")]
	private RadioButton _rbCrossRefNo;

	[CompilerGenerated]
	[AccessedThroughProperty("rbCrossRefYes")]
	private RadioButton _rbCrossRefYes;

	[CompilerGenerated]
	[AccessedThroughProperty("ButtonOK")]
	private Button _ButtonOK;

	[CompilerGenerated]
	[AccessedThroughProperty("ButtonCancel")]
	private Button _ButtonCancel;

	private FormMain GUIMain;

	internal virtual GroupBox gpCrossRef
	{
		[CompilerGenerated]
		get
		{
			return _gpCrossRef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_gpCrossRef = value;
		}
	}

	internal virtual RadioButton rbCrossRefNo
	{
		[CompilerGenerated]
		get
		{
			return _rbCrossRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rbCrossRefNo = value;
		}
	}

	internal virtual RadioButton rbCrossRefYes
	{
		[CompilerGenerated]
		get
		{
			return _rbCrossRefYes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rbCrossRefYes = value;
		}
	}

	internal virtual Button ButtonOK
	{
		[CompilerGenerated]
		get
		{
			return _ButtonOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ButtonOK = value;
		}
	}

	internal virtual Button ButtonCancel
	{
		[CompilerGenerated]
		get
		{
			return _ButtonCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ButtonCancel = value;
		}
	}

	public bool bCrossRefNo => rbCrossRefNo.Checked;

	public bool bCrossRefYes => rbCrossRefYes.Checked;

	public FormCrossRef()
	{
		Load += FormOptionen_Load;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this._gpCrossRef = new System.Windows.Forms.GroupBox();
		this._rbCrossRefNo = new System.Windows.Forms.RadioButton();
		this._rbCrossRefYes = new System.Windows.Forms.RadioButton();
		this._ButtonOK = new System.Windows.Forms.Button();
		this._ButtonCancel = new System.Windows.Forms.Button();
		this._gpCrossRef.SuspendLayout();
		base.SuspendLayout();
		this._gpCrossRef.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._gpCrossRef.Controls.Add(this._rbCrossRefNo);
		this._gpCrossRef.Controls.Add(this._rbCrossRefYes);
		this._gpCrossRef.ForeColor = System.Drawing.SystemColors.HotTrack;
		this._gpCrossRef.Location = new System.Drawing.Point(17, 12);
		this._gpCrossRef.Name = "gpCrossRef";
		this._gpCrossRef.Size = new System.Drawing.Size(193, 70);
		this._gpCrossRef.TabIndex = 6;
		this._gpCrossRef.TabStop = false;
		this._gpCrossRef.Text = "Generate extended Cross reference";
		this._rbCrossRefNo.AutoSize = true;
		this._rbCrossRefNo.ForeColor = System.Drawing.SystemColors.Desktop;
		this._rbCrossRefNo.Location = new System.Drawing.Point(6, 19);
		this._rbCrossRefNo.Name = "rbCrossRefNo";
		this._rbCrossRefNo.Size = new System.Drawing.Size(39, 17);
		this._rbCrossRefNo.TabIndex = 0;
		this._rbCrossRefNo.Text = "No";
		this._rbCrossRefNo.UseVisualStyleBackColor = true;
		this._rbCrossRefYes.AutoSize = true;
		this._rbCrossRefYes.Checked = true;
		this._rbCrossRefYes.ForeColor = System.Drawing.SystemColors.Desktop;
		this._rbCrossRefYes.Location = new System.Drawing.Point(6, 42);
		this._rbCrossRefYes.Name = "rbCrossRefYes";
		this._rbCrossRefYes.Size = new System.Drawing.Size(43, 17);
		this._rbCrossRefYes.TabIndex = 1;
		this._rbCrossRefYes.TabStop = true;
		this._rbCrossRefYes.Text = "Yes";
		this._rbCrossRefYes.UseVisualStyleBackColor = true;
		this._ButtonOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._ButtonOK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._ButtonOK.FlatAppearance.MouseDownBackColor = System.Drawing.Color.PaleTurquoise;
		this._ButtonOK.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._ButtonOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._ButtonOK.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
		this._ButtonOK.Location = new System.Drawing.Point(294, 19);
		this._ButtonOK.Name = "ButtonOK";
		this._ButtonOK.Size = new System.Drawing.Size(75, 23);
		this._ButtonOK.TabIndex = 2;
		this._ButtonOK.Text = "Save";
		this._ButtonOK.UseVisualStyleBackColor = true;
		this._ButtonCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._ButtonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._ButtonCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.PaleTurquoise;
		this._ButtonCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._ButtonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._ButtonCancel.Location = new System.Drawing.Point(213, 19);
		this._ButtonCancel.Name = "ButtonCancel";
		this._ButtonCancel.Size = new System.Drawing.Size(75, 23);
		this._ButtonCancel.TabIndex = 3;
		this._ButtonCancel.Text = "Abort";
		this._ButtonCancel.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(383, 130);
		base.ControlBox = false;
		base.Controls.Add(this._ButtonOK);
		base.Controls.Add(this._ButtonCancel);
		base.Controls.Add(this._gpCrossRef);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.Name = "FormCrossRef";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "CrossRef";
		this._gpCrossRef.ResumeLayout(false);
		this._gpCrossRef.PerformLayout();
		base.ResumeLayout(false);
	}

	private void FormOptionen_Load(object sender, EventArgs e)
	{
		ToolTip toolTip = new ToolTip();
		toolTip.AutoPopDelay = 5000;
		toolTip.InitialDelay = 1000;
		toolTip.ReshowDelay = 500;
		toolTip.ShowAlways = true;
		toolTip.SetToolTip(gpCrossRef, "Please check if you want to generate CrossRef crossreference information");
		GUIMain = Owner as FormMain;
		if (GUIMain != null)
		{
			rbCrossRefNo.Checked = GUIMain.bCrossRefNo;
			rbCrossRefYes.Checked = GUIMain.bCrossRefYes;
		}
	}

	private void RichTextBoxStatus_TextChanged(object sender, EventArgs e)
	{
	}
}
