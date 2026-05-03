//double Calculate(double num1, double num2, char operation)
//{
//    double result = 0;

//	switch (operation)
//	{
//		case '+':
//			result = num1 + num2;
//			break;
//        case '-':
//            result = num1 - num2;
//            break;
//        case '*':
//            result = num1 * num2;
//            break;
//        case '/':
//            result = num1 / num2;
//            break;
//	}

//    return result;
//}

//Console.WriteLine("Add num1:");
//Num1: string num1Str = Console.ReadLine();
//if(num1Str == "")
//{
//    Console.WriteLine("Input required, add again : ");
//    goto Num1;
//}
//double num1 = double.Parse(num1Str);




//Console.WriteLine("Add operation : (+,-,*,/)");
//Operation: string operationStr = Console.ReadLine();
//if(operationStr == "")
//{
//    Console.WriteLine("Input required, add again:");
//    goto Operation;
//}


//char operation = char.Parse(operationStr);
//char[] operations = ['+', '-', '*', '/'];

//if (!IsInOperations(operations, operation))
//{
//    Console.WriteLine("Operation is wrong, try again:");
//    goto Operation;
//}


//Console.WriteLine("Add num2:");
//Num2: string num2Str = Console.ReadLine();
//if (num2Str == "")
//{
//    Console.WriteLine("Input required, add again : ");
//    goto Num2;
//}
//double num2 = double.Parse(num2Str);


//if(operation == '/' && num2 == 0)
//{
//    Console.WriteLine("Num2 can't be zero for divide, add again:");
//    goto Num2;
//}

//double res = Calculate(num1, num2, operation);
//Console.WriteLine("Result:" + res);


//bool IsInOperations(char[] operations, char operation)
//{
//    foreach (var item in operations)
//    {
//        if (item == operation)
//        {
//            return true;
//        }
//    }
//    return false;
//}



//int a = 5;
//int b = a;
//b = 10;

//Console.WriteLine(a);
//Console.WriteLine(b);

//int[] arr1 = [2, 3, 4, 5];
//int[] arr2 = arr1;
//arr2[0] = 100;

//Console.WriteLine(arr1[0]);
//Console.WriteLine(arr2[0]);

//string name = "Murad";
//string name2 = name;
//name2 = "Ramiz";
//Console.WriteLine(name);
//Console.WriteLine(name2);


//string text = "Kamal bey bele Kamal olmaz !";
//Console.WriteLine(text.ToLower());
//Console.WriteLine(text.ToUpper());
//Console.WriteLine(text.Trim());
//Console.WriteLine(text.Length);
//for (int i = 0; i < text.Length; i++)
//{
//    Console.WriteLine(text[i]);
//}

//Console.WriteLine(text.Substring(3, 5));

//Console.WriteLine(text.Contains("bey"));

//string[] words = text.Split(" ");
//Console.WriteLine(words.Length);


//Console.WriteLine(text.StartsWith("Kamal"));
//Console.WriteLine(text.LastIndexOf("o"));

//Console.WriteLine(text.Replace("Kamal","Murad"));




//Console.WriteLine(string.IsNullOrWhiteSpace(text));



//string text = Console.ReadLine();

//if(string.IsNullOrWhiteSpace(text))
//{
//    Console.WriteLine("Empty");
//}
//else
//{
//    Console.WriteLine("Fill");
//}

//string name = "Zaur";
//string surname = "Isazade";
//string fullName = string.Concat(name, " ", surname);
//Console.WriteLine(fullName);

//string str = "Hello Zaur bey";

//string result = str.Substring(0,4) + "...";

//Console.WriteLine(result);

//string text = "Salam Kamal";


//void ShowItems(int a, params int[] nums)
//{
//    foreach (var item in nums)
//    {
//        Console.WriteLine(item);
//    }
//}

//ShowItems(2, 3, 4, 5);


//bool CheckStr(string source, string str)
//{
//    return source.Trim().ToLower().Contains(str.Trim().ToLower());
//}

//bool res = CheckStr("Azerbaycan", "azer");
//Console.WriteLine(res);

//int[] arr1 = new int[4];

//int[] arr2 = new int[] { 2, 3, 4, 5 };

//int[] arr3 = { 2, 3, 4, 5, 6, 7 };

//int[] arr4 = [2, 3, 4, 5, 6, 9];

//Console.WriteLine(arr4[arr4.Length - 1]);

//int[,] arr = { { 2, 3, 4 }, { 5, 6, 7 } };

//Console.WriteLine(arr[1,1]);



int[] numbers = [2, 33, 55, 6, 7, 8, 9];

//var result = Array.Find(numbers, m => m >= 5);
//var result = Array.FindAll(numbers, m => m >= 5);

//foreach (var item in result)
//{
//    Console.WriteLine(item);
//}

//Array.Sort(numbers);
//Array.Reverse(numbers);
//foreach (var item in numbers)
//{
//    Console.WriteLine(item);
//}

//var res = Array.Exists(numbers, s => s == 55);
//Console.WriteLine(res);

//Array.Fill(numbers, 5);

// var t =Array.Empty<int>();

//foreach (var item in numbers)
//{
//    Console.WriteLine(item);
//}

//var res = Array.FindLastIndex(numbers, m=>m>7);


//int[] nums = [2, 3, 4, 5, 6];
//Array.Resize(ref nums, 6);
//nums[5] = 100;
//Console.WriteLine(nums[5]);


//method yazirsiz. Method employee-lerin adlarindan ibaret array
//ve employee adi qebul edecek. hemin method adin hemin arrayin icinde
//nece eded oldugunu qaytarmalidir
