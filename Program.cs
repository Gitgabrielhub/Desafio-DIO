using System.Text;
using hospedagem.Models;

List<Pessoa> Hospedes = new List<Pessoa>();

Pessoa pessoa1 = new Pessoa("gabriel", "fonseca");
Pessoa pessoa2 = new Pessoa("Rafaela", "fonseca");

Hospedes.Add(pessoa1);
Hospedes.Add(pessoa2);

Suite suite = new Suite(tipoSuite: "premium", capacidade: 3,valorDiaria: 300);

//Reserva reserva = new Reserva();
//reserva.Dias