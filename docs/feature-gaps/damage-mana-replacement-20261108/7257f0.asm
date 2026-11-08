  7257f0:	55                   	push   rbp
  7257f1:	48 89 e5             	mov    rbp,rsp
  7257f4:	53                   	push   rbx
  7257f5:	48 83 ec 28          	sub    rsp,0x28
  7257f9:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  7257fd:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  725800:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  725804:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  725807:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  72580b:	7e 4f                	jle    72585c
  72580d:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  725811:	74 25                	je     725838
  725813:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  725816:	89 c2                	mov    edx,eax
  725818:	f7 da                	neg    edx
  72581a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72581e:	48 05 c0 01 00 00    	add    rax,0x1c0
  725824:	b9 01 00 00 00       	mov    ecx,0x1
  725829:	be e5 01 00 00       	mov    esi,0x1e5
  72582e:	48 89 c7             	mov    rdi,rax
  725831:	e8 aa 53 ee ff       	call   60abe0
  725836:	eb 25                	jmp    72585d
  725838:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72583c:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  725843:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  725846:	b9 01 00 00 00       	mov    ecx,0x1
  72584b:	89 c2                	mov    edx,eax
  72584d:	be e5 01 00 00       	mov    esi,0x1e5
  725852:	48 89 df             	mov    rdi,rbx
  725855:	e8 86 53 ee ff       	call   60abe0
  72585a:	eb 01                	jmp    72585d
  72585c:	90                   	nop
  72585d:	48 83 c4 28          	add    rsp,0x28
  725861:	5b                   	pop    rbx
  725862:	c9                   	leave
  725863:	c3                   	ret
