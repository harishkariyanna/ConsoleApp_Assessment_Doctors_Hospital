
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;    
using System;
using System.Data;
using System.Data.SqlClient;

public class Program
{
    public static string connectionString = "server=HARISHKAVANA;database=Doctor;integrated security=true;trustservercertificate=true;";
    public static void Main(string[] args)
    {
        while (true) { 
            Console.WriteLine("\n\n---------Welcome to Doctor Management System---------\n");
            Console.WriteLine("1. Add New Doctor");
            Console.WriteLine("2. View All Doctors");
            Console.WriteLine("3. Update Doctor Details");
            Console.WriteLine("4. Delete Doctor");
            Console.WriteLine("5. Count all the Doctors");
            Console.WriteLine("6. Search Doctors by Department");
            Console.Write("Please select an option: ");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    AddDoctor();
                    break;
                case "2":
                    ViewDoctors();
                    break;
                case "3":
                    UpdateDoctor();
                    break;
                case "4":
                    DeleteDoctor();
                    break;
                case "5":
                    CountDoctors();
                    break;
                case "6":
                    SearchDoctorsByDepartment();
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }

    }
    static void AddDoctor()
    {
        Console.Write("Enter Doctor Name: ");
        string name = Console.ReadLine();
        Console.Write("Enter Department: ");
        string dept = Console.ReadLine();
        Console.Write("Enter Hospital Branch: ");
        string branch = Console.ReadLine();
        Console.Write("Enter Address: ");
        string address = Console.ReadLine();
        Console.Write("Enter Phone Number: ");
        string phone = Console.ReadLine();
        Console.Write("Enter Qualification: ");
        string qualification = Console.ReadLine();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("InsertDoctor", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DoctorName", name);
            cmd.Parameters.AddWithValue("@Department", dept);
            cmd.Parameters.AddWithValue("@HospitalBranch", branch);
            cmd.Parameters.AddWithValue("@Address", address);
            cmd.Parameters.AddWithValue("@PhoneNumber", phone);
            cmd.Parameters.AddWithValue("@Qualification", qualification);

            try
            {
                cmd.ExecuteNonQuery();
                Console.WriteLine("Doctor added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding doctor: " + ex.Message);
            }
            conn.Close();
        }
    }
    static void ViewDoctors()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("GetAllDoctors", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            try
            {
                cmd.ExecuteNonQuery();
                SqlDataReader reader = cmd.ExecuteReader();
                Console.WriteLine("Doctor ID\tName\tDepartment\tHospital Branch\tAddress\tPhone Number\tQualification");    
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["DoctorID"]}\t{reader["DoctorName"]}\t{reader["Department"]}\t{reader["HospitalBranch"]}\t{reader["Address"]}\t{reader["PhoneNumber"]}\t{reader["Qualification"]}");
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error viewing doctors: " + ex.Message);
            }
            conn.Close();
        }
    }
    static void UpdateDoctor()
    {
        Console.Write("Enter Doctor ID to update: ");
        int id = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter New Doctor Name: ");
        string name = Console.ReadLine();
        Console.Write("Enter New Department: ");
        string dept = Console.ReadLine();
        Console.Write("Enter New Hospital Branch: ");
        string branch = Console.ReadLine();
        Console.Write("Enter New Address: ");
        string address = Console.ReadLine();
        Console.Write("Enter New Phone Number: ");
        string phone = Console.ReadLine();
        Console.Write("Enter New Qualification: ");
        string qualification = Console.ReadLine();
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("UpdateDoctor", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DoctorID", id);
            cmd.Parameters.AddWithValue("@DoctorName", name);
            cmd.Parameters.AddWithValue("@Department", dept);
            cmd.Parameters.AddWithValue("@HospitalBranch", branch);
            cmd.Parameters.AddWithValue("@Address", address);
            cmd.Parameters.AddWithValue("@PhoneNumber", phone);
            cmd.Parameters.AddWithValue("@Qualification", qualification);
            try
            {
                cmd.ExecuteNonQuery();
                Console.WriteLine("Doctor updated successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating doctor: " + ex.Message);
            }
            conn.Close();
        }
    }
    static void DeleteDoctor()
    {
        Console.Write("Enter Doctor ID to delete: ");
        int id = Convert.ToInt32(Console.ReadLine());
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("DeleteDoctor", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DoctorID", id);
            try
            {
                cmd.ExecuteNonQuery();
                Console.WriteLine("Doctor deleted successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting doctor: " + ex.Message);
            }
            conn.Close();
        }
    }
    static void CountDoctors()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("CountDoctor", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            try
            {
                int count = (int)cmd.ExecuteScalar();
                Console.WriteLine($"Total number of doctors: {count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error counting doctors: " + ex.Message);
            }
            conn.Close();
        }
    }
    static void SearchDoctorsByDepartment()
    {
        Console.Write("Enter Department to search: ");
        string dept = Console.ReadLine();
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("SearchDoctorsByDepartment", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Department", dept);
            try
            {
                SqlDataReader reader = cmd.ExecuteReader();
                Console.WriteLine("Doctor ID\tName\tDepartment\tHospital Branch\tAddress\tPhone Number\tQualification");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["DoctorID"]}\t{reader["DoctorName"]}\t{reader["Department"]}\t{reader["HospitalBranch"]}\t{reader["Address"]}\t{reader["PhoneNumber"]}\t{reader["Qualification"]}");
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error searching doctors: " + ex.Message);
            }
            conn.Close();
        }
    }
}