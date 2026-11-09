  6166da:	55                   	push   rbp
  6166db:	48 89 e5             	mov    rbp,rsp
  6166de:	48 83 ec 30          	sub    rsp,0x30
  6166e2:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6166e6:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6166e9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6166ed:	48 8d 90 68 01 00 00 	lea    rdx,[rax+0x168]
  6166f4:	48 8d 45 d4          	lea    rax,[rbp-0x2c]
  6166f8:	48 89 c6             	mov    rsi,rax
  6166fb:	48 89 d7             	mov    rdi,rdx
  6166fe:	e8 55 d1 ed ff       	call   4f3858
  616703:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  616707:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  61670b:	48 05 68 01 00 00    	add    rax,0x168
  616711:	48 89 c7             	mov    rdi,rax
  616714:	e8 65 d1 ed ff       	call   4f387e
  616719:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  61671d:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  616721:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  616725:	48 89 d6             	mov    rsi,rdx
  616728:	48 89 c7             	mov    rdi,rax
  61672b:	e8 8e 48 f3 ff       	call   54afbe
  616730:	84 c0                	test   al,al
  616732:	74 11                	je     616745
  616734:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  616738:	48 89 c7             	mov    rdi,rax
  61673b:	e8 a0 48 f3 ff       	call   54afe0
  616740:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  616743:	eb 05                	jmp    61674a
  616745:	b8 00 00 00 00       	mov    eax,0x0
  61674a:	c9                   	leave
  61674b:	c3                   	ret
