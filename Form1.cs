namespace FastReadDisk;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;


public partial class Form1 : Form
{

    static string strBigText;

    public Form1()
    {
        InitializeComponent();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        ToDOO();
        txtVidi.Text = strBigText;
    }

    static async Task<string> ToDOO()
    {
        string rootPath = @"C:\"; // Specify the root directory
        string strLista = "";
        rootPath = @"Q:\Project\";

        var entries = await ReadDirectoryTreeAsync(rootPath);

        foreach (var entry in entries)
        {
            //Console.WriteLine(entry);
            strLista += entry.ToString() + Environment.NewLine;
        }
        
        strBigText = strLista;        
        return strLista;
    }

    static async Task<List<string>> ReadDirectoryTreeAsync(string rootPath)
    {
        var entries = new ConcurrentBag<string>();

        // Start reading the directory tree asynchronously
        await Task.Run(() => ReadDirectory(rootPath, entries));

        return entries.ToList();
    }


    static void ReadDirectory(string path, ConcurrentBag<string> entries)
    {
        try
        {
            // Get directories and files
            var directories = Directory.EnumerateDirectories(path);
            var files = Directory.EnumerateFiles(path);

            Parallel.ForEach(directories, directory =>
            {
                entries.Add(directory);
                ReadDirectory(directory, entries); // Recursively read each subdirectory
            });

            Parallel.ForEach(files, file =>
            {
                entries.Add(file);
            });
        }
        catch (UnauthorizedAccessException) { /* Handle access exceptions */ }
        catch (PathTooLongException) { /* Handle path too long exceptions */ }
        catch (IOException) { /* Handle IO exceptions */ }
    }

    public void UpdateTextBox(string text)
    {
        if (txtVidi.InvokeRequired)
        {
            txtVidi.Invoke(new Action(() => txtVidi.AppendText(text + Environment.NewLine)));
        }
        else
        {
            txtVidi.AppendText(text + Environment.NewLine);
        }
    }

    private void button2_Click(object sender, EventArgs e)
    {
        txtVidi.Text = strBigText;
    }

    static void StisniMe()
    {
        
    }
}
