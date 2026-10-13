Disassembly of section .text:

00000000004a77fe:
  4a77fe:	55                   	push   rbp
  4a77ff:	48 89 e5             	mov    rbp,rsp
  4a7802:	53                   	push   rbx
  4a7803:	48 83 ec 58          	sub    rsp,0x58
  4a7807:	89 7d bc             	mov    DWORD PTR [rbp-0x44],edi
  4a780a:	89 75 b8             	mov    DWORD PTR [rbp-0x48],esi
  4a780d:	48 89 55 b0          	mov    QWORD PTR [rbp-0x50],rdx
  4a7811:	48 89 4d a8          	mov    QWORD PTR [rbp-0x58],rcx
  4a7815:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  4a781c:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  4a7823:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  4a782a:	00 
  4a782b:	48 c7 45 c0 00 00 00 	mov    QWORD PTR [rbp-0x40],0x0
  4a7832:	00 
  4a7833:	48 c7 45 c8 e8 03 00 	mov    QWORD PTR [rbp-0x38],0x3e8
  4a783a:	00 
  4a783b:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  4a7842:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  4a7849:	00 
  4a784a:	83 7d bc ff          	cmp    DWORD PTR [rbp-0x44],0xffffffff
  4a784e:	0f 84 b6 00 00 00    	je     4a790a
  4a7854:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  4a7859:	0f 84 ab 00 00 00    	je     4a790a
  4a785f:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  4a7864:	0f 84 a0 00 00 00    	je     4a790a
  4a786a:	48 8d 4d d0          	lea    rcx,[rbp-0x30]
  4a786e:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  4a7872:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  4a7876:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4a7879:	48 89 de             	mov    rsi,rbx
  4a787c:	89 c7                	mov    edi,eax
  4a787e:	e8 48 fd ff ff       	call   4a75cb
  4a7883:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  4a7886:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  4a788a:	74 7e                	je     4a790a
  4a788c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4a7890:	48 85 c0             	test   rax,rax
  4a7893:	74 6e                	je     4a7903
  4a7895:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4a7899:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a789c:	48 83 c0 18          	add    rax,0x18
  4a78a0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a78a3:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4a78a7:	48 89 d7             	mov    rdi,rdx
  4a78aa:	ff d0                	call   rax
  4a78ac:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4a78b0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4a78b4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a78b7:	48 83 c0 20          	add    rax,0x20
  4a78bb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a78be:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4a78c2:	48 89 d7             	mov    rdi,rdx
  4a78c5:	ff d0                	call   rax
  4a78c7:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4a78ca:	48 83 6d e8 02       	sub    QWORD PTR [rbp-0x18],0x2
  4a78cf:	83 45 e4 02          	add    DWORD PTR [rbp-0x1c],0x2
  4a78d3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a78d7:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4a78da:	66 89 10             	mov    WORD PTR [rax],dx
  4a78dd:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  4a78e0:	48 8d 5d c0          	lea    rbx,[rbp-0x40]
  4a78e4:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4a78e8:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4a78eb:	49 89 d8             	mov    r8,rbx
  4a78ee:	89 c6                	mov    esi,eax
  4a78f0:	bf 01 00 00 00       	mov    edi,0x1
  4a78f5:	e8 4a f9 ff ff       	call   4a7244
  4a78fa:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  4a78fd:	83 7d e0 01          	cmp    DWORD PTR [rbp-0x20],0x1
  4a7901:	75 07                	jne    4a790a
  4a7903:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  4a790a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4a790e:	48 85 c0             	test   rax,rax
  4a7911:	74 1f                	je     4a7932
  4a7913:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4a7917:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a791a:	48 83 c0 10          	add    rax,0x10
  4a791e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a7921:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4a7925:	48 89 d7             	mov    rdi,rdx
  4a7928:	ff d0                	call   rax
  4a792a:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  4a7931:	00 
  4a7932:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  4a7935:	48 83 c4 58          	add    rsp,0x58
  4a7939:	5b                   	pop    rbx
  4a793a:	c9                   	leave
  4a793b:	c3                   	ret
