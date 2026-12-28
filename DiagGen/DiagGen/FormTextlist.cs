using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace DiagGen;

[DesignerGenerated]
public class FormTextlist : Form
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("gpTextlist")]
	private GroupBox _gpTextlist;

	[CompilerGenerated]
	[AccessedThroughProperty("rbTextlistNo")]
	private RadioButton _rbTextlistNo;

	[CompilerGenerated]
	[AccessedThroughProperty("rbTextlistYes")]
	private RadioButton _rbTextlistYes;

	[CompilerGenerated]
	[AccessedThroughProperty("ButtonOK")]
	private Button _ButtonOK;

	[CompilerGenerated]
	[AccessedThroughProperty("ButtonCancel")]
	private Button _ButtonCancel;

	private FormMain GUIMain;

	internal virtual GroupBox gpTextlist
	{
		[CompilerGenerated]
		get
		{
			return _gpTextlist;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_gpTextlist = value;
		}
	}

	internal virtual RadioButton rbTextlistNo
	{
		[CompilerGenerated]
		get
		{
			return _rbTextlistNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rbTextlistNo = value;
		}
	}

	internal virtual RadioButton rbTextlistYes
	{
		[CompilerGenerated]
		get
		{
			return _rbTextlistYes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rbTextlistYes = value;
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

	public bool bTextlistNo => rbTextlistNo.Checked;

	public bool bTextlistYes => rbTextlistYes.Checked;

	public FormTextlist()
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
		this._gpTextlist = new System.Windows.Forms.GroupBox();
		this._rbTextlistNo = new System.Windows.Forms.RadioButton();
		this._rbTextlistYes = new System.Windows.Forms.RadioButton();
		this._ButtonOK = new System.Windows.Forms.Button();
		this._ButtonCancel = new System.Windows.Forms.Button();
		this._gpTextlist.SuspendLayout();
		base.SuspendLayout();
		this._gpTextlist.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._gpTextlist.Controls.Add(this._rbTextlistNo);
		this._gpTextlist.Controls.Add(this._rbTextlistYes);
		this._gpTextlist.ForeColor = System.Drawing.SystemColors.HotTrack;
		this._gpTextlist.Location = new System.Drawing.Point(17, 12);
		this._gpTextlist.Name = "gpTextlist";
		this._gpTextlist.Size = new System.Drawing.Size(148, 70);
		this._gpTextlist.TabIndex = 6;
		this._gpTextlist.TabStop = false;
		this._gpTextlist.Text = "Generate Textlist";
		this._rbTextlistNo.AutoSize = true;
		this._rbTextlistNo.Checked = true;
		this._rbTextlistNo.ForeColor = System.Drawing.SystemColors.Desktop;
		this._rbTextlistNo.Location = new System.Drawing.Point(6, 19);
		this._rbTextlistNo.Name = "rbTextlistNo";
		this._rbTextlistNo.Size = new System.Drawing.Size(39, 17);
		this._rbTextlistNo.TabIndex = 0;
		this._rbTextlistNo.TabStop = true;
		this._rbTextlistNo.Text = "No";
		this._rbTextlistNo.UseVisualStyleBackColor = true;
		this._rbTextlistYes.AutoSize = true;
		this._rbTextlistYes.ForeColor = System.Drawing.SystemColors.Desktop;
		this._rbTextlistYes.Location = new System.Drawing.Point(6, 42);
		this._rbTextlistYes.Name = "rbTextlistYes";
		this._rbTextlistYes.Size = new System.Drawing.Size(43, 17);
		this._rbTextlistYes.TabIndex = 1;
		this._rbTextlistYes.Text = "Yes";
		this._rbTextlistYes.UseVisualStyleBackColor = true;
		this._ButtonOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._ButtonOK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._ButtonOK.FlatAppearance.MouseDownBackColor = System.Drawing.Color.PaleTurquoise;
		this._ButtonOK.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._ButtonOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._ButtonOK.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
		this._ButtonOK.Location = new System.Drawing.Point(252, 19);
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
		this._ButtonCancel.Location = new System.Drawing.Point(171, 19);
		this._ButtonCancel.Name = "ButtonCancel";
		this._ButtonCancel.Size = new System.Drawing.Size(75, 23);
		this._ButtonCancel.TabIndex = 3;
		this._ButtonCancel.Text = "Abort";
		this._ButtonCancel.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(362, 130);
		base.ControlBox = false;
		base.Controls.Add(this._ButtonOK);
		base.Controls.Add(this._ButtonCancel);
		base.Controls.Add(this._gpTextlist);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.Name = "FormTextlist";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Textlist";
		this._gpTextlist.ResumeLayout(false);
		this._gpTextlist.PerformLayout();
		base.ResumeLayout(false);
	}

	private void FormOptionen_Load(object sender, EventArgs e)
	{
		ToolTip toolTip = new ToolTip();
		toolTip.AutoPopDelay = 5000;
		toolTip.InitialDelay = 1000;
		toolTip.ReshowDelay = 500;
		toolTip.ShowAlways = true;
		toolTip.SetToolTip(gpTextlist, "Please check if you want to generate Textlist crossreference information");
		GUIMain = Owner as FormMain;
		if (GUIMain != null)
		{
			rbTextlistNo.Checked = GUIMain.bTextlistNo;
			rbTextlistYes.Checked = GUIMain.bTextlistYes;
		}
	}

	private void RichTextBoxStatus_TextChanged(object sender, EventArgs e)
	{
	}
}
