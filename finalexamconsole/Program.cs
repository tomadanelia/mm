HttpClient ht = new HttpClient();
ht.BaseAddress = new Uri("https://localhost:7291");
StringContent content = new StringContent("?x=5&y=7",System.Text.Encoding.UTF8,"application/x-www-form-urlencoded");
HttpResponseMessage msg=ht.PostAsync("/api/math", content).Result;
if (msg.IsSuccessStatusCode)
{
    String result = msg.Content.ReadAsStringAsync().Result;
    Console.WriteLine(result);
}