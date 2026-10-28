
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000064a790:
  64a790:	55                   	push   rbp
  64a791:	48 89 e5             	mov    rbp,rsp
  64a794:	41 54                	push   r12
  64a796:	53                   	push   rbx
  64a797:	48 83 ec 50          	sub    rsp,0x50
  64a79b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  64a79f:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  64a7a3:	89 55 bc             	mov    DWORD PTR [rbp-0x44],edx
  64a7a6:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  64a7ab:	0f 84 62 03 00 00    	je     64ab13
  64a7b1:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  64a7b8:	00 
  64a7b9:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  64a7c0:	00 
  64a7c1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64a7c5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a7c8:	48 83 c0 08          	add    rax,0x8
  64a7cc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a7cf:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  64a7d3:	48 89 d7             	mov    rdi,rdx
  64a7d6:	ff d0                	call   rax
  64a7d8:	85 c0                	test   eax,eax
  64a7da:	0f 95 c0             	setne  al
  64a7dd:	84 c0                	test   al,al
  64a7df:	74 30                	je     64a811
  64a7e1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64a7e5:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  64a7e9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64a7ed:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  64a7f3:	48 8b 05 ce 3c 84 01 	mov    rax,QWORD PTR [rip+0x1843cce]        # 1e8e4c8
  64a7fa:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  64a801:	89 d6                	mov    esi,edx
  64a803:	48 89 c7             	mov    rdi,rax
  64a806:	e8 23 0c e7 ff       	call   4bb42e
  64a80b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  64a80f:	eb 51                	jmp    64a862
  64a811:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64a815:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a818:	48 83 c0 10          	add    rax,0x10
  64a81c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a81f:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  64a823:	48 89 d7             	mov    rdi,rdx
  64a826:	ff d0                	call   rax
  64a828:	85 c0                	test   eax,eax
  64a82a:	0f 95 c0             	setne  al
  64a82d:	84 c0                	test   al,al
  64a82f:	0f 84 e1 02 00 00    	je     64ab16
  64a835:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64a839:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  64a83d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a841:	48 89 c7             	mov    rdi,rax
  64a844:	e8 a5 f6 e6 ff       	call   4b9eee
  64a849:	85 c0                	test   eax,eax
  64a84b:	0f 95 c0             	setne  al
  64a84e:	84 c0                	test   al,al
  64a850:	74 10                	je     64a862
  64a852:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a856:	48 89 c7             	mov    rdi,rax
  64a859:	e8 36 53 fb ff       	call   5ffb94
  64a85e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  64a862:	c6 45 d0 6d          	mov    BYTE PTR [rbp-0x30],0x6d
  64a866:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a86a:	48 89 c7             	mov    rdi,rax
  64a86d:	e8 58 f6 e6 ff       	call   4b9eca
  64a872:	89 45 d1             	mov    DWORD PTR [rbp-0x2f],eax
  64a875:	c7 45 d5 00 00 00 00 	mov    DWORD PTR [rbp-0x2b],0x0
  64a87c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a880:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a886:	be 01 00 00 00       	mov    esi,0x1
  64a88b:	48 89 c7             	mov    rdi,rax
  64a88e:	e8 a7 9f e8 ff       	call   4d483a
  64a893:	3d 10 27 00 00       	cmp    eax,0x2710
  64a898:	0f 9f c0             	setg   al
  64a89b:	84 c0                	test   al,al
  64a89d:	74 66                	je     64a905
  64a89f:	44 8b 65 d5          	mov    r12d,DWORD PTR [rbp-0x2b]
  64a8a3:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a8a7:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a8ad:	be 02 00 00 00       	mov    esi,0x2
  64a8b2:	48 89 c7             	mov    rdi,rax
  64a8b5:	e8 80 9f e8 ff       	call   4d483a
  64a8ba:	89 c3                	mov    ebx,eax
  64a8bc:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a8c0:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a8c6:	be 01 00 00 00       	mov    esi,0x1
  64a8cb:	48 89 c7             	mov    rdi,rax
  64a8ce:	e8 67 9f e8 ff       	call   4d483a
  64a8d3:	89 c1                	mov    ecx,eax
  64a8d5:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  64a8da:	89 c8                	mov    eax,ecx
  64a8dc:	f7 ea                	imul   edx
  64a8de:	c1 fa 05             	sar    edx,0x5
  64a8e1:	89 c8                	mov    eax,ecx
  64a8e3:	c1 f8 1f             	sar    eax,0x1f
  64a8e6:	89 d1                	mov    ecx,edx
  64a8e8:	29 c1                	sub    ecx,eax
  64a8ea:	89 4d a8             	mov    DWORD PTR [rbp-0x58],ecx
  64a8ed:	89 da                	mov    edx,ebx
  64a8ef:	89 d0                	mov    eax,edx
  64a8f1:	c1 fa 1f             	sar    edx,0x1f
  64a8f4:	f7 7d a8             	idiv   DWORD PTR [rbp-0x58]
  64a8f7:	25 ff 00 00 00       	and    eax,0xff
  64a8fc:	41 8d 04 04          	lea    eax,[r12+rax*1]
  64a900:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64a903:	eb 72                	jmp    64a977
  64a905:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a909:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a90f:	be 01 00 00 00       	mov    esi,0x1
  64a914:	48 89 c7             	mov    rdi,rax
  64a917:	e8 1e 9f e8 ff       	call   4d483a
  64a91c:	85 c0                	test   eax,eax
  64a91e:	0f 9f c0             	setg   al
  64a921:	84 c0                	test   al,al
  64a923:	74 52                	je     64a977
  64a925:	44 8b 65 d5          	mov    r12d,DWORD PTR [rbp-0x2b]
  64a929:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a92d:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a933:	be 02 00 00 00       	mov    esi,0x2
  64a938:	48 89 c7             	mov    rdi,rax
  64a93b:	e8 fa 9e e8 ff       	call   4d483a
  64a940:	6b d8 64             	imul   ebx,eax,0x64
  64a943:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a947:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a94d:	be 01 00 00 00       	mov    esi,0x1
  64a952:	48 89 c7             	mov    rdi,rax
  64a955:	e8 e0 9e e8 ff       	call   4d483a
  64a95a:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  64a95d:	89 da                	mov    edx,ebx
  64a95f:	89 d0                	mov    eax,edx
  64a961:	c1 fa 1f             	sar    edx,0x1f
  64a964:	f7 7d ac             	idiv   DWORD PTR [rbp-0x54]
  64a967:	89 c1                	mov    ecx,eax
  64a969:	89 c8                	mov    eax,ecx
  64a96b:	25 ff 00 00 00       	and    eax,0xff
  64a970:	41 8d 04 04          	lea    eax,[r12+rax*1]
  64a974:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64a977:	8b 55 d5             	mov    edx,DWORD PTR [rbp-0x2b]
  64a97a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a97e:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  64a985:	0f be c0             	movsx  eax,al
  64a988:	83 e0 3f             	and    eax,0x3f
  64a98b:	c1 e0 08             	shl    eax,0x8
  64a98e:	8d 04 02             	lea    eax,[rdx+rax*1]
  64a991:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64a994:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a998:	be 10 00 00 00       	mov    esi,0x10
  64a99d:	48 89 c7             	mov    rdi,rax
  64a9a0:	e8 3d 9f e8 ff       	call   4d48e2
  64a9a5:	85 c0                	test   eax,eax
  64a9a7:	0f 95 c0             	setne  al
  64a9aa:	84 c0                	test   al,al
  64a9ac:	74 21                	je     64a9cf
  64a9ae:	8b 45 d5             	mov    eax,DWORD PTR [rbp-0x2b]
  64a9b1:	05 00 40 00 00       	add    eax,0x4000
  64a9b6:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64a9b9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a9bd:	ba 00 00 00 00       	mov    edx,0x0
  64a9c2:	be 10 00 00 00       	mov    esi,0x10
  64a9c7:	48 89 c7             	mov    rdi,rax
  64a9ca:	e8 c9 e9 f5 ff       	call   5a9398
  64a9cf:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a9d3:	be 05 00 00 00       	mov    esi,0x5
  64a9d8:	48 89 c7             	mov    rdi,rax
  64a9db:	e8 26 9f e8 ff       	call   4d4906
  64a9e0:	85 c0                	test   eax,eax
  64a9e2:	75 1c                	jne    64aa00
  64a9e4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a9e8:	be 06 00 00 00       	mov    esi,0x6
  64a9ed:	48 89 c7             	mov    rdi,rax
  64a9f0:	e8 11 9f e8 ff       	call   4d4906
  64a9f5:	85 c0                	test   eax,eax
  64a9f7:	75 07                	jne    64aa00
  64a9f9:	b8 01 00 00 00       	mov    eax,0x1
  64a9fe:	eb 05                	jmp    64aa05
  64aa00:	b8 00 00 00 00       	mov    eax,0x0
  64aa05:	84 c0                	test   al,al
  64aa07:	74 0b                	je     64aa14
  64aa09:	8b 45 d5             	mov    eax,DWORD PTR [rbp-0x2b]
  64aa0c:	05 00 80 00 00       	add    eax,0x8000
  64aa11:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64aa14:	8b 5d d5             	mov    ebx,DWORD PTR [rbp-0x2b]
  64aa17:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64aa1b:	48 05 c0 01 00 00    	add    rax,0x1c0
  64aa21:	be 9b 00 00 00       	mov    esi,0x9b
  64aa26:	48 89 c7             	mov    rdi,rax
  64aa29:	e8 0c 9e e8 ff       	call   4d483a
  64aa2e:	83 e0 07             	and    eax,0x7
  64aa31:	c1 e0 10             	shl    eax,0x10
  64aa34:	8d 04 03             	lea    eax,[rbx+rax*1]
  64aa37:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64aa3a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64aa3e:	be 00 00 20 00       	mov    esi,0x200000
  64aa43:	48 89 c7             	mov    rdi,rax
  64aa46:	e8 97 9e e8 ff       	call   4d48e2
  64aa4b:	85 c0                	test   eax,eax
  64aa4d:	0f 95 c0             	setne  al
  64aa50:	84 c0                	test   al,al
  64aa52:	74 0b                	je     64aa5f
  64aa54:	8b 45 d5             	mov    eax,DWORD PTR [rbp-0x2b]
  64aa57:	05 00 00 08 00       	add    eax,0x80000
  64aa5c:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64aa5f:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  64aa64:	74 1c                	je     64aa82
  64aa66:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64aa6a:	be 04 00 00 00       	mov    esi,0x4
  64aa6f:	48 89 c7             	mov    rdi,rax
  64aa72:	e8 41 9f e8 ff       	call   4d49b8
  64aa77:	85 c0                	test   eax,eax
  64aa79:	74 07                	je     64aa82
  64aa7b:	b8 01 00 00 00       	mov    eax,0x1
  64aa80:	eb 05                	jmp    64aa87
  64aa82:	b8 00 00 00 00       	mov    eax,0x0
  64aa87:	84 c0                	test   al,al
  64aa89:	74 0b                	je     64aa96
  64aa8b:	8b 45 d5             	mov    eax,DWORD PTR [rbp-0x2b]
  64aa8e:	05 00 00 00 10       	add    eax,0x10000000
  64aa93:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64aa96:	8b 5d d5             	mov    ebx,DWORD PTR [rbp-0x2b]
  64aa99:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64aa9d:	48 89 c7             	mov    rdi,rax
  64aaa0:	e8 53 31 f8 ff       	call   5cdbf8
  64aaa5:	25 ff 00 00 00       	and    eax,0xff
  64aaaa:	c1 e0 14             	shl    eax,0x14
  64aaad:	8d 04 03             	lea    eax,[rbx+rax*1]
  64aab0:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64aab3:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  64aab7:	79 24                	jns    64aadd
  64aab9:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  64aabd:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  64aac1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  64aac5:	41 b8 64 00 00 00    	mov    r8d,0x64
  64aacb:	b9 09 00 00 00       	mov    ecx,0x9
  64aad0:	48 89 de             	mov    rsi,rbx
  64aad3:	48 89 c7             	mov    rdi,rax
  64aad6:	e8 6f d9 ff ff       	call   64844a
  64aadb:	eb 3a                	jmp    64ab17
  64aadd:	48 8b 05 e4 39 84 01 	mov    rax,QWORD PTR [rip+0x18439e4]        # 1e8e4c8
  64aae4:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64aaeb:	48 85 c0             	test   rax,rax
  64aaee:	74 27                	je     64ab17
  64aaf0:	48 8b 05 d1 39 84 01 	mov    rax,QWORD PTR [rip+0x18439d1]        # 1e8e4c8
  64aaf7:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64aafe:	48 8d 5d d0          	lea    rbx,[rbp-0x30]
  64ab02:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  64ab05:	ba 09 00 00 00       	mov    edx,0x9
  64ab0a:	48 89 de             	mov    rsi,rbx
  64ab0d:	89 cf                	mov    edi,ecx
  64ab0f:	ff d0                	call   rax
  64ab11:	eb 04                	jmp    64ab17
  64ab13:	90                   	nop
  64ab14:	eb 01                	jmp    64ab17
  64ab16:	90                   	nop
  64ab17:	48 83 c4 50          	add    rsp,0x50
  64ab1b:	5b                   	pop    rbx
  64ab1c:	41 5c                	pop    r12
  64ab1e:	c9                   	leave
  64ab1f:	c3                   	ret
