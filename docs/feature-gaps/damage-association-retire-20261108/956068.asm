  956068:	55                   	push   rbp
  956069:	48 89 e5             	mov    rbp,rsp
  95606c:	53                   	push   rbx
  95606d:	48 83 ec 48          	sub    rsp,0x48
  956071:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  956075:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  956079:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  95607d:	48 89 c7             	mov    rdi,rax
  956080:	e8 2d ff ff ff       	call   955fb2
  956085:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  956089:	48 c7 45 e0 01 00 00 	mov    QWORD PTR [rbp-0x20],0x1
  956090:	00
  956091:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  956095:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  956099:	48 89 d6             	mov    rsi,rdx
  95609c:	48 89 c7             	mov    rdi,rax
  95609f:	e8 66 07 00 00       	call   95680a
  9560a4:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  9560a8:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  9560ac:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  9560b0:	48 89 d6             	mov    rsi,rdx
  9560b3:	48 89 c7             	mov    rdi,rax
  9560b6:	e8 20 ff ff ff       	call   955fdb
  9560bb:	84 c0                	test   al,al
  9560bd:	74 39                	je     9560f8
  9560bf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  9560c3:	48 89 c7             	mov    rdi,rax
  9560c6:	e8 e7 fe ff ff       	call   955fb2
  9560cb:	48 89 c3             	mov    rbx,rax
  9560ce:	48 c7 45 e8 01 00 00 	mov    QWORD PTR [rbp-0x18],0x1
  9560d5:	00
  9560d6:	48 8d 55 e8          	lea    rdx,[rbp-0x18]
  9560da:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  9560de:	48 89 d6             	mov    rsi,rdx
  9560e1:	48 89 c7             	mov    rdi,rax
  9560e4:	e8 21 07 00 00       	call   95680a
  9560e9:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  9560ed:	48 89 de             	mov    rsi,rbx
  9560f0:	48 89 c7             	mov    rdi,rax
  9560f3:	e8 69 07 00 00       	call   956861
  9560f8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  9560fc:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  956100:	48 8d 50 ac          	lea    rdx,[rax-0x54]
  956104:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  956108:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  95610c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  956110:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  956114:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  956118:	48 89 d6             	mov    rsi,rdx
  95611b:	48 89 c7             	mov    rdi,rax
  95611e:	e8 8f 07 00 00       	call   9568b2
  956123:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  956127:	48 83 c4 48          	add    rsp,0x48
  95612b:	5b                   	pop    rbx
  95612c:	c9                   	leave
  95612d:	c3                   	ret
