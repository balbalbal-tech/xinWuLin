  94f796:	55                   	push   rbp
  94f797:	48 89 e5             	mov    rbp,rsp
  94f79a:	41 54                	push   r12
  94f79c:	53                   	push   rbx
  94f79d:	48 83 ec 60          	sub    rsp,0x60
  94f7a1:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  94f7a5:	89 75 94             	mov    DWORD PTR [rbp-0x6c],esi
  94f7a8:	48 8b 05 19 ed 53 01 	mov    rax,QWORD PTR [rip+0x153ed19]        # 1e8e4c8
  94f7af:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  94f7b6:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  94f7b9:	89 d6                	mov    esi,edx
  94f7bb:	48 89 c7             	mov    rdi,rax
  94f7be:	e8 6b bc b6 ff       	call   4bb42e
  94f7c3:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  94f7c7:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  94f7cc:	0f 84 2f 02 00 00    	je     94fa01
  94f7d2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  94f7d6:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  94f7dc:	83 f8 0d             	cmp    eax,0xd
  94f7df:	0f 85 1f 02 00 00    	jne    94fa04
  94f7e5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  94f7e9:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  94f7ef:	85 c0                	test   eax,eax
  94f7f1:	0f 8e 10 02 00 00    	jle    94fa07
  94f7f7:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  94f7fb:	8b 80 ec 00 00 00    	mov    eax,DWORD PTR [rax+0xec]
  94f801:	85 c0                	test   eax,eax
  94f803:	0f 84 01 02 00 00    	je     94fa0a
  94f809:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  94f80d:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  94f813:	48 8b 05 ae ec 53 01 	mov    rax,QWORD PTR [rip+0x153ecae]        # 1e8e4c8
  94f81a:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  94f821:	89 d6                	mov    esi,edx
  94f823:	48 89 c7             	mov    rdi,rax
  94f826:	e8 03 bc b6 ff       	call   4bb42e
  94f82b:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  94f82f:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  94f834:	74 1a                	je     94f850
  94f836:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  94f83a:	48 89 c7             	mov    rdi,rax
  94f83d:	e8 88 a6 b6 ff       	call   4b9eca
  94f842:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  94f846:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  94f84c:	39 d0                	cmp    eax,edx
  94f84e:	74 07                	je     94f857
  94f850:	b8 01 00 00 00       	mov    eax,0x1
  94f855:	eb 05                	jmp    94f85c
  94f857:	b8 00 00 00 00       	mov    eax,0x0
  94f85c:	84 c0                	test   al,al
  94f85e:	0f 85 a9 01 00 00    	jne    94fa0d
  94f864:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  94f868:	48 89 c7             	mov    rdi,rax
  94f86b:	e8 24 03 cb ff       	call   5ffb94
  94f870:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  94f874:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  94f879:	0f 84 91 01 00 00    	je     94fa10
  94f87f:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  94f883:	48 89 c7             	mov    rdi,rax
  94f886:	e8 eb 66 00 00       	call   955f76
  94f88b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  94f88f:	48 05 c8 68 00 00    	add    rax,0x68c8
  94f895:	48 89 c7             	mov    rdi,rax
  94f898:	e8 ef 66 00 00       	call   955f8c
  94f89d:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  94f8a1:	eb 29                	jmp    94f8cc
  94f8a3:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  94f8a7:	48 89 c7             	mov    rdi,rax
  94f8aa:	e8 a7 67 00 00       	call   956056
  94f8af:	8b 00                	mov    eax,DWORD PTR [rax]
  94f8b1:	3b 45 94             	cmp    eax,DWORD PTR [rbp-0x6c]
  94f8b4:	0f 94 c0             	sete   al
  94f8b7:	84 c0                	test   al,al
  94f8b9:	75 40                	jne    94f8fb
  94f8bb:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  94f8bf:	be 00 00 00 00       	mov    esi,0x0
  94f8c4:	48 89 c7             	mov    rdi,rax
  94f8c7:	e8 4c 67 00 00       	call   956018
  94f8cc:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  94f8d0:	48 05 c8 68 00 00    	add    rax,0x68c8
  94f8d6:	48 89 c7             	mov    rdi,rax
  94f8d9:	e8 d4 66 00 00       	call   955fb2
  94f8de:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  94f8e2:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  94f8e6:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  94f8ea:	48 89 d6             	mov    rsi,rdx
  94f8ed:	48 89 c7             	mov    rdi,rax
  94f8f0:	e8 e6 66 00 00       	call   955fdb
  94f8f5:	84 c0                	test   al,al
  94f8f7:	75 aa                	jne    94f8a3
  94f8f9:	eb 01                	jmp    94f8fc
  94f8fb:	90                   	nop
  94f8fc:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  94f900:	48 05 c8 68 00 00    	add    rax,0x68c8
  94f906:	48 89 c7             	mov    rdi,rax
  94f909:	e8 a4 66 00 00       	call   955fb2
  94f90e:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  94f912:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  94f916:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  94f91a:	48 89 d6             	mov    rsi,rdx
  94f91d:	48 89 c7             	mov    rdi,rax
  94f920:	e8 b6 66 00 00       	call   955fdb
  94f925:	84 c0                	test   al,al
  94f927:	0f 84 e4 00 00 00    	je     94fa11
  94f92d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  94f931:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  94f938:	00 00 00
  94f93b:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  94f93f:	48 89 c7             	mov    rdi,rax
  94f942:	e8 0f 67 00 00       	call   956056
  94f947:	0f b6 40 0e          	movzx  eax,BYTE PTR [rax+0xe]
  94f94b:	0f be d8             	movsx  ebx,al
  94f94e:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  94f952:	48 89 c7             	mov    rdi,rax
  94f955:	e8 fc 66 00 00       	call   956056
  94f95a:	0f b7 40 0c          	movzx  eax,WORD PTR [rax+0xc]
  94f95e:	0f b7 c0             	movzx  eax,ax
  94f961:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  94f967:	b9 00 00 00 00       	mov    ecx,0x0
  94f96c:	89 da                	mov    edx,ebx
  94f96e:	89 c6                	mov    esi,eax
  94f970:	48 8b 05 a9 df 53 01 	mov    rax,QWORD PTR [rip+0x153dfa9]        # 1e8d920
  94f977:	48 89 c7             	mov    rdi,rax
  94f97a:	e8 c1 07 d7 ff       	call   6c0140
  94f97f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  94f983:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  94f988:	74 48                	je     94f9d2
  94f98a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  94f98e:	44 8b a0 e0 68 00 00 	mov    r12d,DWORD PTR [rax+0x68e0]
  94f995:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  94f999:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94f99c:	48 83 c0 18          	add    rax,0x18
  94f9a0:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  94f9a3:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  94f9a7:	48 89 c7             	mov    rdi,rax
  94f9aa:	e8 a7 66 00 00       	call   956056
  94f9af:	0f b6 40 0e          	movzx  eax,BYTE PTR [rax+0xe]
  94f9b3:	0f be d0             	movsx  edx,al
  94f9b6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  94f9ba:	be 26 00 00 00       	mov    esi,0x26
  94f9bf:	48 89 c7             	mov    rdi,rax
  94f9c2:	ff d3                	call   rbx
  94f9c4:	41 8d 14 04          	lea    edx,[r12+rax*1]
  94f9c8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  94f9cc:	89 90 e0 68 00 00    	mov    DWORD PTR [rax+0x68e0],edx
  94f9d2:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  94f9d6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  94f9da:	48 89 d6             	mov    rsi,rdx
  94f9dd:	48 89 c7             	mov    rdi,rax
  94f9e0:	e8 35 00 00 00       	call   94fa1a
  94f9e5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  94f9e9:	48 8d 90 c8 68 00 00 	lea    rdx,[rax+0x68c8]
  94f9f0:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  94f9f4:	48 89 c6             	mov    rsi,rax
  94f9f7:	48 89 d7             	mov    rdi,rdx
  94f9fa:	e8 69 66 00 00       	call   956068
  94f9ff:	eb 10                	jmp    94fa11
  94fa01:	90                   	nop
  94fa02:	eb 0d                	jmp    94fa11
  94fa04:	90                   	nop
  94fa05:	eb 0a                	jmp    94fa11
  94fa07:	90                   	nop
  94fa08:	eb 07                	jmp    94fa11
  94fa0a:	90                   	nop
  94fa0b:	eb 04                	jmp    94fa11
  94fa0d:	90                   	nop
  94fa0e:	eb 01                	jmp    94fa11
  94fa10:	90                   	nop
  94fa11:	48 83 c4 60          	add    rsp,0x60
  94fa15:	5b                   	pop    rbx
  94fa16:	41 5c                	pop    r12
  94fa18:	c9                   	leave
  94fa19:	c3                   	ret
