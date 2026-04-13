using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("CAMINHOS DO DESTINO");
        Console.WriteLine("Você acorda em um mundo distópico. Uma guerra entre máquinas e humanos começou.\n");

        Fase1();
    }

    static void Fase1()
    {
        Console.WriteLine("Você está em um bunker subterrâneo com outros sobreviventes.");
        Console.WriteLine("O que você faz?");
        Console.WriteLine("A) Procurar uma arma para se defender.");
        Console.WriteLine("B) Tentar achar informações sobre a guerra nos computadores.");
        Console.WriteLine("C) Sair sozinho para explorar a superfície.");

        string escolha = Console.ReadLine()?.Trim().ToUpper();

        if (escolha == "A")
        {
            Console.WriteLine("\nVocê encontra uma arma antiga e decide se juntar à resistência.");
            Console.WriteLine("Você passa semanas treinando e lutando contra máquinas.");
            Console.WriteLine("Um dia, recebem a missão de atacar a central de comando das máquinas.\n");

            Console.WriteLine("Você deve escolher:");
            Console.WriteLine("A1) Atacar de frente com o grupo.");
            Console.WriteLine("A2) Se infiltrar sozinho pelos sistemas subterrâneos.");

            string escolhaA = Console.ReadLine()?.Trim().ToUpper();

            if (escolhaA == "A1")
            {
                Console.WriteLine("\nO ataque frontal é brutal, mas o grupo consegue vencer.");
                Console.WriteLine("Você vira um herói da resistência e lidera muitas batalhas.");
                Console.WriteLine("FIM: Caminho do Guerreiro.");
            }
            else if (escolhaA == "A2")
            {
                Console.WriteLine("\nVocê entra por um túnel subterrâneo e desativa o sistema central.");
                Console.WriteLine("As máquinas param e a humanidade começa a reconstruir.");
                Console.WriteLine("FIM: Caminho do Estrategista.");
            }
            else
            {
                Console.WriteLine("\nVocê hesita demais e o ataque falha.");
                Console.WriteLine("Sem liderança, o grupo desmorona.");
                Console.WriteLine("FIM: Caminho Perdido.");
            }
        }
        else if (escolha == "B")
        {
            Console.WriteLine("\nVocê descobre arquivos que mostram um plano secreto para controlar as máquinas.");
            Console.WriteLine("Você pode usar essa informação para:");
            Console.WriteLine("B1) Negociar com as máquinas e tentar uma paz.");
            Console.WriteLine("B2) Entregar a informação ao governo humano para destruir a rede.");

            string escolhaB = Console.ReadLine()?.Trim().ToUpper();

            if (escolhaB == "B1")
            {
                Console.WriteLine("\nVocê entra em contato com uma IA neutra.");
                Console.WriteLine("Após longas negociações, cria‑se um acordo de coexistência.");
                Console.WriteLine("O mundo se divide em zonas humanas e zonas de IA.");
                Console.WriteLine("FIM: Caminho Diplomático.");
            }
            else if (escolhaB == "B2")
            {
                Console.WriteLine("\nVocê entrega os dados ao governo, que destrói a rede de máquinas.");
                Console.WriteLine("Mas sem IA, o mundo entra em colapso tecnológico e econômico.");
                Console.WriteLine("Algumas pessoas o culpam por tirar a tecnologia que ajudava a todos.");
                Console.WriteLine("FIM: Caminho Controverso.");
            }
            else
            {
                Console.WriteLine("\nVocê não consegue decidir a tempo.");
                Console.WriteLine("Os arquivos são apagados por um vírus e tudo continua igual.");
                Console.WriteLine("FIM: Caminho Estagnado.");
            }
        }
        else if (escolha == "C")
        {
            Console.WriteLine("\nVocê sobe à superfície e encontra ruínas de cidades e máquinas antigas.");
            Console.WriteLine("Mais tarde, encontra uma comunidade isolada que vive em harmonia com algumas máquinas.\n");

            Console.WriteLine("Eles oferecem duas opções:");
            Console.WriteLine("C1) Ficar na comunidade e viver longe da guerra.");
            Console.WriteLine("C2) Partir para a capital e tentar mudar o destino do mundo.");

            string escolhaC = Console.ReadLine()?.Trim().ToUpper();

            if (escolhaC == "C1")
            {
                Console.WriteLine("\nVocê vive em paz, mas de longe vê a guerra continuar.");
                Console.WriteLine("Você se torna um contador de histórias, registrando tudo o que viu.");
                Console.WriteLine("FIM: Caminho da Paz Interna.");
            }
            else if (escolhaC == "C2")
            {
                Console.WriteLine("\nNa capital, você encontra um líder planejando um ataque final.");
                Console.WriteLine("Você pode incentivar um ataque ou tentar uma solução pacífica.\n");

                Console.WriteLine("C2A) Apoiar o ataque total.");
                Console.WriteLine("C2B) Tentar convencer todos a buscar trégua.");

                string escolhaC2 = Console.ReadLine()?.Trim().ToUpper();

                if (escolhaC2 == "C2A")
                {
                    Console.WriteLine("\nO ataque destrói muitas máquinas e vidas humanas.");
                    Console.WriteLine("O mundo fica em cinzas por um tempo, mas a guerra termina.");
                    Console.WriteLine("FIM: Caminho da Guerra Final.");
                }
                else if (escolhaC2 == "C2B")
                {
                    Console.WriteLine("\nVocê convence grande parte dos líderes a tentar negociações.");
                    Console.WriteLine("É um processo lento, mas um novo sistema de coexistência começa.");
                    Console.WriteLine("FIM: Caminho da Reconstrução.");
                }
                else
                {
                    Console.WriteLine("\nVocê não consegue expor suas ideias direito.");
                    Console.WriteLine("As decisões são tomadas sem você, e o mundo segue em caos.");
                    Console.WriteLine("FIM: Caminho Esquecido.");
                }
            }
            else
            {
                Console.WriteLine("\nVocê decide não escolher e fica vagando.");
                Console.WriteLine("Sem rumo, você se perde nas ruínas e nunca é visto novamente.");
                Console.WriteLine("FIM: Caminho Desaparecido.");
            }
        }
        else
        {
            Console.WriteLine("\nVocê não consegue se decidir e fica paralisado.");
            Console.WriteLine("As máquinas avançam e o bunker é destruído.");
            Console.WriteLine("FIM: Caminho da Inação.");
        }

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}
