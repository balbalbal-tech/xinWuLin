
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006418f8:
  6418f8:	55                   	push   rbp
  6418f9:	48 89 e5             	mov    rbp,rsp
  6418fc:	48 83 ec 40          	sub    rsp,0x40
  641900:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  641904:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  641908:	89 55 cc             	mov    DWORD PTR [rbp-0x34],edx
  64190b:	89 4d c8             	mov    DWORD PTR [rbp-0x38],ecx
  64190e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  641912:	48 89 c7             	mov    rdi,rax
  641915:	e8 8e 0a eb ff       	call   4f23a8
  64191a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  64191e:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  641925:	83 7d c8 00          	cmp    DWORD PTR [rbp-0x38],0x0
  641929:	0f 84 bb 00 00 00    	je     6419ea
  64192f:	eb 56                	jmp    641987
  641931:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  641935:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  641938:	48 8b 05 89 cb 84 01 	mov    rax,QWORD PTR [rip+0x184cb89]        # 1e8e4c8
  64193f:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  641946:	89 d6                	mov    esi,edx
  641948:	48 89 c7             	mov    rdi,rax
  64194b:	e8 de 9a e7 ff       	call   4bb42e
  641950:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  641954:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  641958:	48 89 c7             	mov    rdi,rax
  64195b:	e8 6a 85 e7 ff       	call   4b9eca
  641960:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  641963:	0f 94 c0             	sete   al
  641966:	84 c0                	test   al,al
  641968:	74 0d                	je     641977
  64196a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64196e:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  641971:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  641974:	90                   	nop
  641975:	eb 7f                	jmp    6419f6
  641977:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64197b:	48 89 c7             	mov    rdi,rax
  64197e:	e8 89 09 eb ff       	call   4f230c
  641983:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  641987:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  64198c:	0f 95 c0             	setne  al
  64198f:	84 c0                	test   al,al
  641991:	75 9e                	jne    641931
  641993:	eb 61                	jmp    6419f6
  641995:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  641999:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  64199c:	48 8b 05 25 cb 84 01 	mov    rax,QWORD PTR [rip+0x184cb25]        # 1e8e4c8
  6419a3:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6419aa:	89 d6                	mov    esi,edx
  6419ac:	48 89 c7             	mov    rdi,rax
  6419af:	e8 88 35 e9 ff       	call   4d4f3c
  6419b4:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6419b8:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6419bc:	48 89 c7             	mov    rdi,rax
  6419bf:	e8 06 85 e7 ff       	call   4b9eca
  6419c4:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  6419c7:	0f 94 c0             	sete   al
  6419ca:	84 c0                	test   al,al
  6419cc:	74 0c                	je     6419da
  6419ce:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6419d2:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6419d5:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  6419d8:	eb 1c                	jmp    6419f6
  6419da:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6419de:	48 89 c7             	mov    rdi,rax
  6419e1:	e8 26 09 eb ff       	call   4f230c
  6419e6:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6419ea:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6419ef:	0f 95 c0             	setne  al
  6419f2:	84 c0                	test   al,al
  6419f4:	75 9f                	jne    641995
  6419f6:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6419f9:	c9                   	leave
  6419fa:	c3                   	ret
