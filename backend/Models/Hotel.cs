using System;
namespace backend.Models;

public class Hotel
{
    public int id { get; set; }
    public string name { get; set; }
    public TimeOnly check_in_time { get; set; }
    public TimeOnly check_out_time { get; set; }
}