# Zadanie_8a

@JakubPacz ➜ /workspaces/Zadanie_8a (main) $ time curl -i http://localhost:5206/sequential
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 12:28:08 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"userName":"Jan Kowalski","ordersCount":15}
real    0m2.700s
user    0m0.008s
sys     0m0.009s
                    ^

@JakubPacz ➜ /workspaces/Zadanie_8a (main) $ time curl -i http://localhost:5206/concurrent
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 12:28:55 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"userName":"Jan Kowalski","ordersCount":15}
real    0m1.019s
user    0m0.004s
sys     0m0.005s
@JakubPacz ➜ /workspaces/Zadanie_8a (main) $ 