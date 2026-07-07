class Program{
    static void Main(){

        

        int aux;
        double frequencia;
        int[] numeros = new int[5];
        int[] numerosJaContados = new int[5];

        Console.WriteLine("Inserindo valores no vetor: ");
        for (int i = 0; i < 5; i++){
            Console.WriteLine($"Digite o termo {i+1}: ");
            numeros[i] = int.Parse(Console.ReadLine());
        }
        
        for(int i = 0; i < 5; i++){
            
            bool numeroContado;
            for(int j = 0; j < 5; j++){

                if (numeros[j] == numeros[i]){
                    numeroContado = true;
                    break;
                }
            } 
        }

    }
}