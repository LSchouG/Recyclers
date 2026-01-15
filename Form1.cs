/**************************************************************
 * Filw name: Form1.cs
 * Purpose:   1. Creade GUI Form application
 *            2. Provide userinteraction (buttons, textboxes, combobox)
 *            3. Read recyclers data from external file ("recyclers.csv") when launched
 *            4. Display recyclers data after neing read (when app launched)
 *               in ascending alphabetical order (by business name)
 *            5. Display first record in text boxes
 *            6. Navigate through recycler data
 *            7. Search (by name) for a recycler using a binary search
 *            8. Clear textbox fields (make ready for new recycler data)
 *            9. Add a new recycler
 *            10. Update an existing recycler
 *            11. Delete an exixting recycler
 *            12. Launch default browser and open recycler's web site
 *            13 save recycler data to external file ("recycler.csv") when launched
 *            14. Display recyclers data by recycled product (filter)
 * Author: Lars S Gregersen
 * Date: 15-5-2025
 * Version: 1.0
 * NOTES:
 * *************************************************************/
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace ICTPRG443_AT2_Lars_Schou_Gregersen
{
    public partial class Form1 : Form
    {
        // RecyclerList instance (class contains List<Recycler> and associated)
        private List<Recycler> rList;
        // index of current rocord displayed
        private int currentRecord;
        // array of recycle products display in the combobox
        private String[] recyclerProducts;
        public bool isTextFieldValid = true;
        /********************************************************
         * Method: Form1() Constructor method
         * Purpose: 1. Sets up GUI components
         *          2. Initialises private data
         *          3. Sets up recycled products in combobox
         *          4. Reads in external file data and set up in rList
         *          5. Sorts rList by recycler name
         * Inputs: Void
         * Output: Not applicable (Constructor methods have nu output)
         * ******************************************************/
        public Form1()
        {
            InitializeComponent();
            // set currentRecord to first idenx of list (0)
            currentRecord = 0;
            // assign string values of recycled products 
            // these should include all recycled products described for the recyclers
            // in the external file
            recyclerProducts = new string[] { "All Waste", "Electronic Waste", "Green Waste","Hazardous Waste", "Houshold Waste", "Scrap Cars", "Scrap Metal", "Unwanted Items" };
            // clear out any exixting item in combobox 
            filter_ComboBox.Items.Clear();
            // add array of strings (recyclerProducts) into the combobox
            filter_ComboBox.Items.AddRange(recyclerProducts);
            //instantiate the rList
            rList = new List<Recycler>();
            //read data from external file ("recyclers.csv") and populate rList
            ReadData("recyclers.csv");
            filter_ComboBox.SelectedItem = "All Waste";

            //display all recyclers read in from the external file
            // and display the first record in the text boxes
            if (rList.Count > 0)
            {
                DisplayRecyclersList();
                DisplayCurrentRecord();
            }
            else
            {
                MessageBox.Show("There are no recycler records to display", "NO RECORDS!");
            }
        }

        /********************************************************
        * Method:  ReadData()
        * Purpose: Reads external .csv file data and sets up in the recyclerList
        * Inputs:  string filePath the file path and name of the external .csv file
        * Output:  void
        *******************************************************/
        public void ReadData(string filePath)
        {
            // read from external file (filePath)
            try
            {
                if (File.Exists(filePath))
                {
                    // Read file using StreamReader. Read file line by line
                    using (StreamReader file = new StreamReader(filePath))
                    {
                        string line;
                        while ((line = file.ReadLine()) != null)
                        {
                            //Console.Writeline(ln);
                            string[] lineArray = line.Split(',');
                            string name = lineArray[0];
                            string address = lineArray[1];
                            string phone = lineArray[2];
                            string website = lineArray[3];
                            string recycles = lineArray[4];
                            Recycler recycler = new Recycler(name, address, phone, website, recycles);
                            rList.Add(recycler);
                        } // end while
                        // close file object
                        file.Close();

                        //sort recycler list (alphabetically by business name)
                        rList.Sort();
                    }// end using
                }
                else
                {
                    MessageBox.Show("ERROR: No external file exists for : " + filePath, "ERROR!");
                }// end if else
            }
            catch (IOException ioe)
            {
                MessageBox.Show("ERROR: Problem in reading external file for: " + filePath + "\n" + ioe.Message, "ERROR!");
            }
            catch (Exception e)
            {
                MessageBox.Show("ERROR: Problem with exterlan file: " + filePath + "\n" + e.Message, "ERROR!");
            }
            // end try
        }

        /********************************************************
        * Method:  DisplayRecyclersList()
        * Purpose: Display full listing of name, phone and website url
        *          for each recycler in the recycler listing text box
        * Inputs:  void
        * Output:  void
        *******************************************************/
        public void DisplayRecyclersList()
        {
            string displayStr = "Name\t\t\tPhone\t\tWeb Site\r\n";
            displayStr += "---------------------------------------------------------------------------------------------------------------------------\r\n";
            for (int i = 0; i < rList.Count; i++)
            {
                displayStr += rList[i].ToString() + "\r\n";
            }
            recyclerListing_TextBox.Text = displayStr;
        }  

        /********************************************************
        * Method:  DisplayRecyclersList(string filterStr)
        * Purpose: Display full listing of name, phone and website url
        *          for recyclers filtered by combobox
        * Inputs:  string filterStr
        * Output:  void
        *******************************************************/
        public void DisplayRecyclersList(string filterStr)
        {
            string displayStr = "Name\t\t\tPhone\t\tWeb Site\r\n";
            displayStr += "--------------------------------------------------------------------------------------------------------------------------\r\n";
            for (int i = 0; i < rList.Count; i++)
            {
                if (rList[i].Recycles.Contains(filterStr)) 
                {
                     displayStr += rList[i].ToString() + "\r\n";
                } 
            }
            Console.WriteLine("DISPLAY:\n" + displayStr);
            recyclerListing_TextBox.Text = displayStr;
        }  

        /********************************************************
        * Method:  DisplayCurrentRecord()
        * Purpose: Display a single record for a recucler from the rList object
        *          this is chosen by the navigation buttons or the sech by name
        * Inputs:  void
        * Output:  void
        *******************************************************/
        public void DisplayCurrentRecord()
        {
            name_TextBox.Text = rList[currentRecord].Name;
            address_TextBox.Text = rList[currentRecord].Address;
            phone_TextBox.Text = rList[currentRecord].Phone;
            website_TextBox.Text = rList[currentRecord].WebSite;
            recycles_TextBox.Text = rList[currentRecord].Recycles;

        }  

        /********************************************************
        * Method:  comboBox1_SelectedIndexChanged()
        * Purpose: This metod is called when a selection is made from the combobox
        *          Selections come from a string array of the recycled products
        * Inputs:  object sender(the button instance)
        *          EventArgs e (event generated data)
        * Output:  Void
        *******************************************************/
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string filterStr = filter_ComboBox.SelectedItem.ToString();
            if (filterStr.Equals("All Waste"))
            {
                DisplayRecyclersList();
            }
            else
            {
                DisplayRecyclersList(filterStr);
            }
        } 


        /********************************************************
        * Method: IsTextFieldValid
        * Purpose: Validates all input fields (business name, address, phone, website, and recyclables). 
        *          Accumulates error messages for any missing fields.
        * Inputs:  None
        * Output:  Returns a boolean value: true if all fields are filled; false otherwise.
        *          Also updates a shared variable `isTextFieldValid` and constructs an error message string.
        ********************************************************/
        public bool IsTextFieldValid()
        {
            isTextFieldValid = true;
            string errorMessage = "ERROR(S) encountered\n";
            // 1. check Business name
            if (String.IsNullOrEmpty(name_TextBox.Text))
            {
                errorMessage += "Business Name is required\n";
                isTextFieldValid = false;
            }
            // 2. check Address
            if (String.IsNullOrEmpty(address_TextBox.Text))
            {
                errorMessage += "Address is required\n";
                isTextFieldValid = false;
            }
            // 3. check phone
            if (String.IsNullOrEmpty(phone_TextBox.Text))
            {
                errorMessage += "Phone number is required\n";
                isTextFieldValid = false;
            }
            // 4. check phone
            if (String.IsNullOrEmpty(website_TextBox.Text))
            {
                errorMessage += "website is required\n";
                isTextFieldValid = false;
            }
            // 5. check email
            if (String.IsNullOrEmpty(recycles_TextBox.Text))
            {
                errorMessage += "What they recucles is required\n";
                isTextFieldValid = false;
            }
            // display error message if there are errors encountered
            return isTextFieldValid;
        }

        /********************************************************
        * Method: addNew_Button_Click
        * Purpose: Adds a new enrolment record to the list after validating input fields 
        *          and confirming with the user. Then updates the display and locates the added record.
        * Inputs:  None (event handler not tied directly to an event with parameters)
        * Output:  Adds a new record to the list, sorts the list, updates the current record, 
        *          and refreshes the display. Shows messages for input errors or search failures.
        ********************************************************/
        private void addNew_Button_Click()
        {
            if (IsTextFieldValid() == false)
            {
                return;
            }
            else
            {
                // prompt the user to proceed with the save
                DialogResult dialogResult = MessageBox.Show("Do you wish to proceed in adding this new enrolment record?", "NEW ENROLMENT RECORD", MessageBoxButtons.YesNo);
                // if Yes button clicked, then proceed
                if (dialogResult == DialogResult.Yes)
                {
                    // get text from fields and store in variable
                    string name = name_TextBox.Text;
                    string address = address_TextBox.Text;
                    string phone = phone_TextBox.Text;
                    string webSite = website_TextBox.Text;
                    string recycles = recycles_TextBox.Text;

                    // create new buissnes object
                    Recycler newRecycler = new Recycler(name, address, phone, webSite, recycles);
                    rList.Add(newRecycler);
                    rList.Sort();
                    if (String.IsNullOrEmpty(name_TextBox.Text))
                    {
                        MessageBox.Show("ERROR - Name required for displaying", "ERROR!");
                        return;
                    }
                    else
                    {
                        string nameToSearch = name_TextBox.Text;
                        int foundIndex = BinarySearch(nameToSearch);
                        if (foundIndex < 0)
                        {
                            MessageBox.Show("No record found for " + nameToSearch, "NOT FOUND!");
                        }
                        else
                        {
                            currentRecord = foundIndex;
                            DisplayCurrentRecord();
                        }
                    }
                    DisplayRecyclersList();
                    DisplayCurrentRecord();
                }
            }
        } 


        /********************************************************
        * Method:  search_Button_Click()
        * Purpose: This method is called when the seach button is clicked
        *          1. Cheack if the seach text box field is empty
        *          2. if not empty, then runs a binary seach for the name in the List
        *             NOTE: Binary searches only work if the list is sorted by name
        *          3. if found, full record is desplayed in the text boxes
        * Inputs:  object sender (the generated data)
        * Output:  Void
        *******************************************************/
        private void search_Button_Click_1(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(search_TextBox.Text))
            {
                MessageBox.Show("ERROR - Name required for search", "ERROR!");
                return;
            }
            else
            {
                string nameToSearch = search_TextBox.Text;
                int foundIndex = BinarySearch(nameToSearch);
                if (foundIndex < 0)
                {
                    MessageBox.Show("No record found for " + nameToSearch, "NOT FOUND!");
                }
                else
                {
                    currentRecord = foundIndex;
                    MessageBox.Show("Record found for " + nameToSearch + " at index " + currentRecord, "FOUND!");
                    DisplayCurrentRecord();
                }
            }
        } 

        /********************************************************
        * Method:  BinarySearch()
        * Purpose: Search for a recycler's name in the rList object
        *          and returns -1 if not found, index position (0 to n - 1) if found
        *          Search technique used is the binary search, but requires a sorted
        *          List (by recycler name) to do the search
        * Inputs:  string seachName name of the recycler to seach for
        * Output:  int foundIndex
        *******************************************************/
        public int BinarySearch(string searchName) 
        {
            int foundIndex = -1;
            int firstIndex = 0;
            int lastIndex = rList.Count - 1;
            while (firstIndex <= lastIndex)
            {
                int midIndex = (firstIndex + lastIndex) / 2;
                string nameToCompare = rList[midIndex].Name;
                if (nameToCompare.CompareTo(searchName) == 0)
                {
                    foundIndex = midIndex;
                    break;
                }
                else if (nameToCompare.CompareTo(searchName) > 0)
                {
                    lastIndex = midIndex - 1;
                }
                else
                {
                    firstIndex = midIndex + 1;
                }
            }
            return foundIndex;
        }

        /********************************************************
        * Method:  first_button_Click()
        * Purpose: Go to first index and show in fields
        * Inputs:  void
        * Output:  void
        *******************************************************/
        private void first_button_Click(object sender, EventArgs e)
        {
            currentRecord = 0;
            DisplayCurrentRecord();
        }

        /********************************************************
        * Method:  previous_button_Click()
        * Purpose: Go to previous index and show in fields
        * Inputs:  void
        * Output:  void
        *******************************************************/
        private void previous_button_Click(object sender, EventArgs e)
        {
            if (currentRecord == 0)
            {
                currentRecord = rList.Count - 1;
                DisplayCurrentRecord();
            }
            else 
            {
                currentRecord -= 1;
                DisplayCurrentRecord();
            }
        }

        /********************************************************
        * Method:  next_button_Click()
        * Purpose: Go to next index and show in fields
        * Inputs:  void
        * Output:  void
        *******************************************************/
        private void next_button_Click(object sender, EventArgs e)
        {
            if (currentRecord == rList.Count - 1)
            {
                currentRecord = 0;
                DisplayCurrentRecord();
            }
            else
            {
                currentRecord += 1;
                DisplayCurrentRecord();
            }
        }

        /********************************************************
        * Method:  last_button_Click()
        * Purpose: Go to last index and show in fields
        * Inputs:  void
        * Output:  void
        *******************************************************/
        private void last_button_Click(object sender, EventArgs e)
        {
            currentRecord = rList.Count - 1;
            DisplayCurrentRecord();
        }
        /********************************************************
        * Method:  url_button_Click()
        * Purpose: Go to Website url that is providet in the array
        * Inputs:  void
        * Output:  void
        *******************************************************/
        private void url_button_Click(object sender, EventArgs e)
        {
            string url = website_TextBox.Text;
            try
            {
                System.Diagnostics.Process.Start(url);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ERROR!");
            }
        }

        /********************************************************
        * Method:  url_button_Click(object sender, EventArgs e)
        * Purpose: Go to Website url that is providet in the array
        * Inputs:  void
        * Output:  void
        *******************************************************/
        private void clear_button_Click(object sender, EventArgs e)
        {
            name_TextBox.Text = "";
            address_TextBox.Text = "";
            phone_TextBox.Text = "";
            website_TextBox.Text = "";
            recycles_TextBox.Text = "";
        }

        /********************************************************
        * Method: delete_button_Click
        * Purpose: Handles the click event for the "Delete" button. Prompts the user for confirmation 
        *          and deletes the currently selected record if confirmed and if more than one record exists.
        * Inputs:  object sender – the source of the event (the button clicked)
        *          EventArgs e – contains the event data
        * Output:  Removes the selected record from the list and updates the display. 
        *          Displays an error if attempting to delete the last remaining record.
        ********************************************************/
        private void delete_button_Click(object sender, EventArgs e)
        {
            if (!IsTextFieldValid())
            {
                MessageBox.Show("ERRORS, Must have a selected recycler!");
                return;
            }
            else 
            {
                string originalFName = rList[currentRecord].Name;
                DialogResult dialogResult = MessageBox.Show("Do you wish to proceed in delete the record for " + originalFName + "?", "DELETE EXISTING ENROLMENT RECORD", MessageBoxButtons.YesNo);
                // if Yes button clicked, then proceed
                if (dialogResult == DialogResult.Yes)
                {
                    if (rList.Count > 1)
                    {

                        rList.RemoveAt(currentRecord);
                        if (currentRecord != 0)
                        {
                            currentRecord = currentRecord - 1;
                        }

                        DisplayRecyclersList();
                        DisplayCurrentRecord();
                    }
                    else
                    {
                        MessageBox.Show("ERROR:You cant delete all data in the system!", "ERROR!");
                    }
                }
            }
        }

        /********************************************************
        * Method: add_Record_button_Click()
        * Purpose: Handles the click event for the "Add Record" button. Validates the input fields 
        *          and, if valid, proceeds to add a new record by calling the appropriate method.
        * Inputs:  object sender – the source of the event (the button clicked)
        *          EventArgs e – contains the event data
        * Output:  Triggers the addition of a new record if inputs are valid; otherwise, shows an error message.
        ********************************************************/
        private void add_Record_button_Click(object sender, EventArgs e)
        {
            if (IsTextFieldValid())
            {
                addNew_Button_Click(); 
            }
            else
            {
                MessageBox.Show("ERRORS! No field a fill out");
            }
        }

        /********************************************************
        * Method: update_Record_button()
        * Purpose: Handles the update action for the currently selected record. Validates input fields, 
        *          prompts the user for confirmation, and updates the record in the list if confirmed.
        * Inputs:  object sender – the source of the event (the button clicked)
        *          EventArgs e – contains the event data
        * Output:  Updates the current record in the list and refreshes the display with updated data.
        ********************************************************/
        private void update_Record_button(object sender, EventArgs e)
        {
          if (!IsTextFieldValid())
            {
                MessageBox.Show("ERRORS! Must have a selected recycler");
                return;
            }
            else
            {
                string originalFName = rList[currentRecord].Name;
                // prompt the user to proceed with the save
                DialogResult dialogResult = MessageBox.Show("Do you wish to proceed in updating the record for " + originalFName + "?", "UPDATE EXISTING ENROLMENT RECORD", MessageBoxButtons.YesNo);
                // if Yes button clicked, then proceed
                if (dialogResult == DialogResult.Yes)
                {
                    // proceed
                    // get text from fields and store in variable
                    string name = name_TextBox.Text;
                    string address = address_TextBox.Text;
                    string phone = phone_TextBox.Text;
                    string webSite = website_TextBox.Text;
                    string recycles = recycles_TextBox.Text;

                    // create new buissnes object
                    Recycler updatedRecycler = new Recycler(name, address, phone, webSite, recycles);

                    rList[currentRecord] = updatedRecycler;
                    rList.Sort();
                    currentRecord = rList.IndexOf(updatedRecycler);
                    DisplayRecyclersList();
                    DisplayCurrentRecord();
                }
            }
        }

        /********************************************************
        * Method: exit_button_Click()
        * Purpose: Handles the click event of the "Exit" button. Prompts the user to save 
        *          changes to records before exiting the application. If the user agrees, 
        *          the method saves the records to an external CSV file.
        * Inputs:  object sender – the source of the event (the button clicked)
        *          EventArgs e – contains the event data
        * Output:  Saves data to a CSV file if the user selects 'Yes', then closes the application.
        ********************************************************/
        private void exit_button_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("You are to exit the application - do you wish to SAVE changes to all records?", "SAVE!", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                // save all records from the list
                if (rList.Count > 0)
                {
                    // save to external file
                    try
                    {
                        string filePath = @"recyclers.csv";
                        // StreamWriter object
                        StreamWriter sw = new StreamWriter(filePath);
                        // loop through each instance
                        // and write a line for each instance
                        for (int i = 0; i < rList.Count; i++)
                        {
                            sw.WriteLine(rList[i].ToCSVString());
                        }
                        //Close the file
                        sw.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("ERROR: Problem in writing to external file!", "ERROR!");
                    }
                }
            }
            // exit the application
            if (System.Windows.Forms.Application.MessageLoop)
            {
                // WinForms app
                System.Windows.Forms.Application.Exit();
            }
            else
            {
                // Console app
                System.Environment.Exit(1);
            }
        }
    }
}
