using System;
namespace backend.Models;

public class Hotel : Basic
{
    public string name { get; set; }
    public TimeOnly check_in_time { get; set; }
    public TimeOnly check_out_time { get; set; }
}