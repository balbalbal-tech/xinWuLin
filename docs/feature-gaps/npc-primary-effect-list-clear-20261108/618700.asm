  618700:	55                   	push   rbp
  618701:	48 89 e5             	mov    rbp,rsp
  618704:	53                   	push   rbx
  618705:	48 83 ec 18          	sub    rsp,0x18
  618709:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  61870d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  618711:	48 89 c7             	mov    rdi,rax
  618714:	e8 45 2e ea ff       	call   4bb55e
  618719:	48 89 c2             	mov    rdx,rax
  61871c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  618720:	48 89 d6             	mov    rsi,rdx
  618723:	48 89 c7             	mov    rdi,rax
  618726:	e8 c9 2d ea ff       	call   4bb4f4
  61872b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61872f:	48 89 c7             	mov    rdi,rax
  618732:	e8 5d 5b ee ff       	call   4fe294
  618737:	48 89 c3             	mov    rbx,rax
  61873a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61873e:	48 89 c7             	mov    rdi,rax
  618741:	e8 c0 37 ee ff       	call   4fbf06
  618746:	48 89 03             	mov    QWORD PTR [rbx],rax
  618749:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61874d:	48 89 c7             	mov    rdi,rax
  618750:	e8 93 1d 00 00       	call   61a4e8
  618755:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  61875c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  618760:	48 89 c7             	mov    rdi,rax
  618763:	e8 a0 57 ee ff       	call   4fdf08
  618768:	48 89 c3             	mov    rbx,rax
  61876b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61876f:	48 89 c7             	mov    rdi,rax
  618772:	e8 8f 37 ee ff       	call   4fbf06
  618777:	48 89 03             	mov    QWORD PTR [rbx],rax
  61877a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61877e:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  618785:	00
  618786:	48 83 c4 18          	add    rsp,0x18
  61878a:	5b                   	pop    rbx
  61878b:	c9                   	leave
  61878c:	c3                   	ret
