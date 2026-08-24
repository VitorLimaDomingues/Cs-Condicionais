string dia = "sab";

switch(dia)
{
    case "sab":
    case "dom":
        Console.WriteLine("Fim de semana");
        break;
    default:
        Console.WriteLine("Dia útil");
        break;
}