using System;
using System.Diagnostics;
using System.Windows.Forms;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using NAudio.CoreAudioApi;
public partial class MainForm : Form
{
    WaveIn injectMicIn = null;
    WaveOut injectMicOut = null;
    private BufferedWaveProvider bufferedWaveProvider;
    SmbPitchShiftingSampleProvider pitchProvider;
    MMDeviceCollection devices;
    MMDevice singleDevice = null;
    public MainForm()
    {
        InitializeComponent();
    }
    private void MicrophoneAudioModification_Load(object sender, EventArgs e)
    {
        for (int waveInDevice = 0; waveInDevice < WaveIn.DeviceCount; waveInDevice++)
        {
            WaveInCapabilities deviceInfo = WaveIn.GetCapabilities(waveInDevice);
            comboBox1.Items.Add(deviceInfo.ProductName);
            comboBox3.Items.Add(deviceInfo.ProductName);
        }
        for (int waveOutDevice = 0; waveOutDevice < WaveOut.DeviceCount; waveOutDevice++)
        {
            comboBox2.Items.Add(WaveOut.GetCapabilities(waveOutDevice).ProductName);
        }
        devices = new MMDeviceEnumerator().EnumerateAudioEndPoints(DataFlow.All, DeviceState.Active);
        for (int i = 0; i < devices.Count; i++)
        {
            comboBox6.Items.Add(devices[i]);
        }
        comboBox1.SelectedIndex = 0;
        comboBox2.SelectedIndex = 0;
        comboBox3.SelectedIndex = 0;
        comboBox4.SelectedIndex = 7;
        comboBox5.SelectedIndex = 2;
        comboBox6.SelectedIndex = 0;
        Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.RealTime;
        memoryCleaner.Start();
    }
    private void InjectMicrophone()
    {
        injectMicIn = new WaveIn();
        injectMicOut = new WaveOut();
        injectMicIn.DataAvailable += InjectMicOnDataAvailable;
        int bits = 16;
        if (comboBox5.SelectedIndex == 0)
        {
            bits = 8;
        }
        else if (comboBox5.SelectedIndex == 2)
        {
            bits = 24;
        }
        injectMicIn.WaveFormat = new WaveFormat(Int32.Parse(comboBox4.SelectedItem.ToString().Replace("Hz", "").Replace(".", "")), bits, radioButton2.Checked ? 1 : 2);
        injectMicIn.DeviceNumber = comboBox1.SelectedIndex;
        injectMicOut.DeviceNumber = comboBox2.SelectedIndex;
        bufferedWaveProvider = new BufferedWaveProvider(injectMicIn.WaveFormat);
        pitchProvider = new SmbPitchShiftingSampleProvider(bufferedWaveProvider.ToSampleProvider());
        pitchProvider.PitchFactor = getOriginalThing();
        injectMicIn.BufferMilliseconds = 30;
        injectMicIn.NumberOfBuffers = 3;
        injectMicOut.Volume = 1.0F;
        injectMicOut.NumberOfBuffers = 3;
        injectMicOut.Init(pitchProvider);
        injectMicIn.StartRecording();
        injectMicOut.Play();
    }
    private void InjectMicOnDataAvailable(object sender, WaveInEventArgs e)
    {
        if (comboBox6.SelectedItem != null)
        {
            if (checkBox1.Checked)
            {
                if ((singleDevice.AudioMeterInformation.MasterPeakValue * 100) <= 0.1)
                {
                    return;
                }
            }
            if (checkBox3.Checked)
            {
                if ((singleDevice.AudioMeterInformation.MasterPeakValue * 100) >= 70)
                {
                    return;
                }
            }
        }
        bufferedWaveProvider.AddSamples(e.Buffer, 0, e.BytesRecorded);
    }
    private void button1_Click(object sender, EventArgs e)
    {
        if (button1.Text == "Start mixing")
        {
            InjectMicrophone();
        }
        else
        {
            injectMicIn.StopRecording();
            injectMicOut.Stop();
        }
        comboBox1.Enabled = !comboBox1.Enabled;
        comboBox2.Enabled = !comboBox2.Enabled;
        comboBox3.Enabled = !comboBox3.Enabled;
        comboBox4.Enabled = !comboBox4.Enabled;
        comboBox5.Enabled = !comboBox5.Enabled;
        comboBox6.Enabled = !comboBox6.Enabled;
        button1.Text = comboBox1.Enabled ? "Start mixing" : "Stop mixing";
    }
    private void MicrophoneAudioModification_FormClosing(object sender, FormClosingEventArgs e)
    {
        Application.Exit();
    }
    private void trackBar2_Scroll(object sender, EventArgs e)
    {
        label5.Text = "Voice pitch (" + trackBar2.Value + "/20):";
        if (button1.Text.StartsWith("Sto"))
        {
            pitchProvider.PitchFactor = getOriginalThing();
        }
    }
    public float getOriginalThing()
    {
        switch (trackBar2.Value)
        {
            case -20:
                return 0.50F;
            case -19:
                return 0.53F;            
            case -18:
                return 0.55F;        
            case -17:
                return 0.57F;          
            case -16:
                return 0.60F;       
            case -15:
                return 0.63F;          
            case -14:
                return 0.65F;           
            case -13:
                return 0.67F;            
            case -12:
                return 0.70F;            
            case -11:
                return 0.73F;         
            case -10:
                return 0.75F;         
            case -9:
                return 0.77F;     
            case -8:
                return 0.80F;     
            case -7:
                return 0.83F;          
            case -6:
                return 0.85F;     
            case -5:
                return 0.87F;             
            case -4:
                return 0.90F;        
            case -3:
                return 0.93F;            
            case -2:
                return 0.95F;         
            case -1:
                return 0.97F;         
            case 0:
                return 1.0F;   
            case 1:
                return 1.05F;              
            case 2:
                 return 1.10F;               
            case 3:
                return 1.15F;            
            case 4:
                 return 1.20F;               
            case 5:
                return 1.25F;               
            case 6:
               return 1.30F;               
            case 7:
               return 1.35F;                
            case 8:
                return 1.40F;              
            case 9:
               return 1.45F;              
            case 10:
                return 1.50F;            
            case 11:
                return 1.60F;               
            case 12:
                 return 1.65F;               
            case 13:
                return 1.70F;               
            case 14:
                return 1.75F;               
            case 15:
                 return 1.80F;               
            case 16:
                 return 1.85F;              
            case 17:
                 return 1.90F;          
            case 18:
                 return 1.95F;        
            case 19:
                 return 1.99F;            
            case 20:
                 return 2.0F;           
        }
        return 1.0F;
    }
    private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
    {
        comboBox6.SelectedItem = comboBox1.SelectedItem;
    }
    private void checkBox2_CheckedChanged(object sender, EventArgs e)
    {
        singleDevice.AudioSessionManager.AudioSessionControl.SimpleAudioVolume.Mute = checkBox2.Checked;      
    }
    private void memoryCleaner_Tick(object sender, EventArgs e)
    {
        GC.Collect();
    }
    private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
    {
        singleDevice = devices[comboBox6.SelectedIndex];
    }
}