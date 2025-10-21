// See https://aka.ms/new-console-template for more information




// algoritma Sorting (pengurutan) - 4
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static void Main()
    {
        const int MAX_VAL = 10;
        int[] aNumbers = new int[MAX_VAL] { 11, 3, 7, 1, 5, 9, 4, 16, 12, 8 };

        Console.WriteLine("Sebelum diurutkan:");
        PrintArray(aNumbers);

        for (int i = 0; i < aNumbers.Length - 1; i++)
        {
            for (int j = 0; j < aNumbers.Length - i - 1; j++)
            {
                if (aNumbers[j] > aNumbers[j + 1])
                {
                    int temp = aNumbers[j];
                    aNumbers[j] = aNumbers[j + 1];
                    aNumbers[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("\nSetelah diurutkan (Ascending):");
        PrintArray(aNumbers);
    }

    static void PrintArray(int[] arr)
    {
        foreach (int num in arr)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine();
    }
}


// algoritma untuk menampilkan bilangan prima antara 0 sampai 50.  - 5

// 1.Mulai

// 2.Ulangi untuk setiap bilangan i dari 2 sampai 50

// 3.Set prima ← true

// 4.Ulangi untuk setiap bilangan j dari 2 sampai i - 1

// .Jika i mod j = 0, maka prima ← false

// 6.Jika prima = true, tampilkan i

// 7.Selesai



// algoritma untuk menentukan apakah kata tersebut kata cermin atau bukan - 6

// 1.Mulai

// 2.Masukkan sebuah kata

// 3.Balik urutan huruf dari kata tersebut dan simpan sebagai kata_balik

// 4.Bandingkan kata dengan kata_balik

//.Jika kata sama dengan kata_balik, maka tampilkan TRUE (kata cermin)

// .Jika tidak sama, tampilkan FALSE (bukan kata cermin)

//5.Selesai



// algoritma untuk menampilkan kalimat INPUT diatas menjadi OUTPUT (membalik kata dari belakang) - 7

// 1.Mulai

// 2.Masukkan sebuah kalimat

// 3.Pisahkan kalimat menjadi beberapa kata dan simpan dalam sebuah daftar (array/list)

// 4.Balik urutan kata dalam daftar tersebut

// 5.Gabungkan kembali kata-kata hasil pembalikan menjadi satu kalimat

// 6.Tampilkan hasil kalimat yang sudah dibalik

// 7.Selesai



//SELECT
//     o.szOrderId,
//     p.szProductNm,
//     o.decQty,
//     t.szOrderTypeNm
// FROM 
//     tblorder AS o
// JOIN 
//     tblproduct AS p ON o.szProductId = p.szProductId
// JOIN 
//     tblordertype AS t ON p.szOrderTypeId = t.szOrderTypeId;





// 9.Object Oriented Programming(OOP)
// OOP adalah cara pemrograman yang berfokus pada objek, yaitu gabungan data (atribut) dan fungsi (method).
// Tujuannya agar kode lebih mudah dipahami, digunakan ulang, dan dirawat.


// 10. Jenis Iterasi/Looping
// Ada 3 jenis utama:
// for → digunakan saat jumlah perulangan sudah diketahui.
// while → digunakan saat perulangan bergantung pada kondisi tertentu.
// do...while mirip while, tapi dijalankan minimal satu kali.


// 11. Access Modifier
// Digunakan untuk mengatur hak akses terhadap variabel atau method:
// public → bisa diakses dari mana saja.
// private → hanya bisa diakses di dalam kelas itu sendiri.
// protected → bisa diakses oleh kelas itu sendiri dan turunannya (inheritance).


// 12. Try…Catch
// Digunakan untuk menangani error agar program tidak berhenti tiba-tiba.

// 13. Programmer yang baik
// Programmer yang baik adalah orang yang menulis kode bersih, efisien, mudah dipahami, terus belajar hal baru, dan bisa bekerja sama dengan tim.