
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004ca85e:
  4ca85e:	55                   	push   rbp
  4ca85f:	48 89 e5             	mov    rbp,rsp
  4ca862:	41 55                	push   r13
  4ca864:	41 54                	push   r12
  4ca866:	53                   	push   rbx
  4ca867:	48 83 ec 38          	sub    rsp,0x38
  4ca86b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4ca86f:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  4ca872:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  4ca876:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  4ca879:	44 89 45 b0          	mov    DWORD PTR [rbp-0x50],r8d
  4ca87d:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  4ca884:	00 
  4ca885:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  4ca889:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4ca88d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca891:	44 8b 68 44          	mov    r13d,DWORD PTR [rax+0x44]
  4ca895:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca899:	44 8b 60 40          	mov    r12d,DWORD PTR [rax+0x40]
  4ca89d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8a1:	ba 00 00 00 00       	mov    edx,0x0
  4ca8a6:	48 89 c6             	mov    rsi,rax
  4ca8a9:	48 8b 05 38 21 9c 01 	mov    rax,QWORD PTR [rip+0x19c2138]        # 1e8c9e8
  4ca8b0:	48 89 c7             	mov    rdi,rax
  4ca8b3:	e8 b2 87 fe ff       	call   4b306a
  4ca8b8:	89 c3                	mov    ebx,eax
  4ca8ba:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  4ca8bd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ca8c1:	41 b9 10 00 00 00    	mov    r9d,0x10
  4ca8c7:	45 89 e8             	mov    r8d,r13d
  4ca8ca:	44 89 e1             	mov    ecx,r12d
  4ca8cd:	89 de                	mov    esi,ebx
  4ca8cf:	48 89 c7             	mov    rdi,rax
  4ca8d2:	e8 6b 09 00 00       	call   4cb242
  4ca8d7:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4ca8db:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  4ca8e0:	75 40                	jne    4ca922
  4ca8e2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8e6:	48 85 c0             	test   rax,rax
  4ca8e9:	74 06                	je     4ca8f1
  4ca8eb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8ef:	eb 07                	jmp    4ca8f8
  4ca8f1:	48 8d 05 07 71 e9 00 	lea    rax,[rip+0xe97107]        # 13619ff
  4ca8f8:	48 89 c1             	mov    rcx,rax
  4ca8fb:	48 8d 15 de 8b e9 00 	lea    rdx,[rip+0xe98bde]        # 13634e0
  4ca902:	48 8d 35 fb 70 e9 00 	lea    rsi,[rip+0xe970fb]        # 1361a04
  4ca909:	bf 03 00 00 01       	mov    edi,0x1000003
  4ca90e:	b8 00 00 00 00       	mov    eax,0x0
  4ca913:	e8 84 59 a9 00       	call   f6029c
  4ca918:	b8 00 00 00 00       	mov    eax,0x0
  4ca91d:	e9 c8 00 00 00       	jmp    4ca9ea
  4ca922:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca926:	8b 50 40             	mov    edx,DWORD PTR [rax+0x40]
  4ca929:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca92d:	89 90 98 00 00 00    	mov    DWORD PTR [rax+0x98],edx
  4ca933:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca937:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  4ca93a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca93e:	89 90 9c 00 00 00    	mov    DWORD PTR [rax+0x9c],edx
  4ca944:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca948:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  4ca94b:	89 90 a0 00 00 00    	mov    DWORD PTR [rax+0xa0],edx
  4ca951:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca955:	48 8d 50 20          	lea    rdx,[rax+0x20]
  4ca959:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca95d:	48 05 ac 00 00 00    	add    rax,0xac
  4ca963:	48 89 d6             	mov    rsi,rdx
  4ca966:	48 89 c7             	mov    rdi,rax
  4ca969:	e8 7a 0a f8 ff       	call   44b3e8
  4ca96e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca972:	48 05 ac 00 00 00    	add    rax,0xac
  4ca978:	ba 00 00 00 00       	mov    edx,0x0
  4ca97d:	48 89 c6             	mov    rsi,rax
  4ca980:	48 8b 05 61 20 9c 01 	mov    rax,QWORD PTR [rip+0x19c2061]        # 1e8c9e8
  4ca987:	48 89 c7             	mov    rdi,rax
  4ca98a:	e8 db 86 fe ff       	call   4b306a
  4ca98f:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4ca993:	89 82 cc 00 00 00    	mov    DWORD PTR [rdx+0xcc],eax
  4ca999:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca99d:	48 05 58 10 00 00    	add    rax,0x1058
  4ca9a3:	48 89 c7             	mov    rdi,rax
  4ca9a6:	e8 c1 5e 12 00       	call   5f086c
  4ca9ab:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca9af:	48 8d 48 50          	lea    rcx,[rax+0x50]
  4ca9b3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca9b7:	48 05 58 10 00 00    	add    rax,0x1058
  4ca9bd:	ba 4f 00 00 00       	mov    edx,0x4f
  4ca9c2:	48 89 ce             	mov    rsi,rcx
  4ca9c5:	48 89 c7             	mov    rdi,rax
  4ca9c8:	e8 3b 06 f8 ff       	call   44b008
  4ca9cd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca9d1:	0f b7 40 4e          	movzx  eax,WORD PTR [rax+0x4e]
  4ca9d5:	0f b7 c0             	movzx  eax,ax
  4ca9d8:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4ca9dc:	48 98                	cdqe
  4ca9de:	c6 84 02 58 10 00 00 	mov    BYTE PTR [rdx+rax*1+0x1058],0x0
  4ca9e5:	00 
  4ca9e6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca9ea:	48 83 c4 38          	add    rsp,0x38
  4ca9ee:	5b                   	pop    rbx
  4ca9ef:	41 5c                	pop    r12
  4ca9f1:	41 5d                	pop    r13
  4ca9f3:	c9                   	leave
  4ca9f4:	c3                   	ret
