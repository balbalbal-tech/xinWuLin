  b2f8de:	55                   	push   rbp
  b2f8df:	48 89 e5             	mov    rbp,rsp
  b2f8e2:	53                   	push   rbx
  b2f8e3:	48 83 ec 28          	sub    rsp,0x28
  b2f8e7:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  b2f8eb:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  b2f8ee:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  b2f8f3:	74 73                	je     b2f968
  b2f8f5:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  b2f8f8:	89 c7                	mov    edi,eax
  b2f8fa:	e8 ad fd ff ff       	call   b2f6ac
  b2f8ff:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  b2f903:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  b2f908:	74 61                	je     b2f96b
  b2f90a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2f90e:	48 89 c7             	mov    rdi,rax
  b2f911:	e8 a6 4f 9a ff       	call   4d48bc
  b2f916:	89 c3                	mov    ebx,eax
  b2f918:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2f91c:	48 89 c7             	mov    rdi,rax
  b2f91f:	e8 a6 a5 98 ff       	call   4b9eca
  b2f924:	89 da                	mov    edx,ebx
  b2f926:	89 c6                	mov    esi,eax
  b2f928:	48 8b 05 81 d7 35 01 	mov    rax,QWORD PTR [rip+0x135d781]        # 1e8d0b0
  b2f92f:	48 89 c7             	mov    rdi,rax
  b2f932:	e8 df 6c 00 00       	call   b36616
  b2f937:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  b2f93a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2f93e:	48 89 c6             	mov    rsi,rax
  b2f941:	48 8b 05 e0 b3 35 01 	mov    rax,QWORD PTR [rip+0x135b3e0]        # 1e8ad28
  b2f948:	48 89 c7             	mov    rdi,rax
  b2f94b:	e8 ae e5 00 00       	call   b3defe
  b2f950:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  b2f953:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2f957:	ba 01 00 00 00       	mov    edx,0x1
  b2f95c:	89 ce                	mov    esi,ecx
  b2f95e:	48 89 c7             	mov    rdi,rax
  b2f961:	e8 16 02 00 00       	call   b2fb7c
  b2f966:	eb 04                	jmp    b2f96c
  b2f968:	90                   	nop
  b2f969:	eb 01                	jmp    b2f96c
  b2f96b:	90                   	nop
  b2f96c:	48 83 c4 28          	add    rsp,0x28
  b2f970:	5b                   	pop    rbx
  b2f971:	c9                   	leave
  b2f972:	c3                   	ret
