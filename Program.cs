class Program{
    static void Main(){

        int aux = 0;
        double frequencia;
        int contador = 0;
        const int tam = 60;
        int[] numeros = [5,5,8,9,9,9,7,9,6,4,5,9,8,9,9,5,7,8,6,4,5,5,8,9,9,5,7,8,6,4,5,5,8,9,9,5,7,8,6,4,5,5,8,9,9,5,7,8,6,4,5,5,8,9,9,5,7,8,6,4];
        int[] numerosJaContados = new int[tam];
        
        for(int i = 0; i < tam; i++){
            
            bool numeroContado;
            for(int j = 0; j < tam; j++){

                if (numeros[j] == numeros[i]){
                    numeroContado = true;
                    numerosJaContados[j] = numeros[i];
                    break;
                }else {
                    numeroContado = false;
                }

                if (numeroContado == false){
                    for(int k = 0; k < tam; k++){
                        if (aux == numeros[k]){
                        contador++;
                        }
                        numerosJaContados[k] = aux;
                        Console.Write($"\n {aux} {((double)contador / tam) * 100:F1}%");
                        pos++;
                    }
                }
            }
        }

    }
}