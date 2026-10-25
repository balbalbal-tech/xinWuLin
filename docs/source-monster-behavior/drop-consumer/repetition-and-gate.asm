
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004cc7ab:
  4cc7ab:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc7b2:	48 8d 95 38 ff ff ff 	lea    rdx,[rbp-0xc8]
  4cc7b9:	48 8d 8d 3c ff ff ff 	lea    rcx,[rbp-0xc4]
  4cc7c0:	48 89 ce             	mov    rsi,rcx
  4cc7c3:	48 89 c7             	mov    rdi,rax
  4cc7c6:	e8 bf 34 13 00       	call   5ffc8a
  4cc7cb:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  4cc7d1:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  4cc7d4:	48 8b 05 ed 1c 9c 01 	mov    rax,QWORD PTR [rip+0x19c1ced]        # 1e8e4c8
  4cc7db:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  4cc7e2:	8b 95 18 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe8]
  4cc7e8:	89 d6                	mov    esi,edx
  4cc7ea:	48 89 c7             	mov    rdi,rax
  4cc7ed:	e8 4a 87 00 00       	call   4d4f3c
  4cc7f2:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  4cc7f6:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  4cc7fb:	74 32                	je     4cc82f
  4cc7fd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4cc801:	8b 80 78 01 00 00    	mov    eax,DWORD PTR [rax+0x178]
  4cc807:	85 c0                	test   eax,eax
  4cc809:	7e 24                	jle    4cc82f
  4cc80b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4cc80f:	48 05 28 5f 00 00    	add    rax,0x5f28
  4cc815:	48 89 c7             	mov    rdi,rax
  4cc818:	e8 9f ed 06 00       	call   53b5bc
  4cc81d:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  4cc820:	83 7d a4 00          	cmp    DWORD PTR [rbp-0x5c],0x0
  4cc824:	75 09                	jne    4cc82f
  4cc826:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  4cc82c:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  4cc82f:	48 8b 05 92 1c 9c 01 	mov    rax,QWORD PTR [rip+0x19c1c92]        # 1e8e4c8
  4cc836:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  4cc83d:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  4cc840:	89 d6                	mov    esi,edx
  4cc842:	48 89 c7             	mov    rdi,rax
  4cc845:	e8 f2 86 00 00       	call   4d4f3c
  4cc84a:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  4cc84e:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc855:	8b 80 20 12 00 00    	mov    eax,DWORD PTR [rax+0x1220]
  4cc85b:	25 ff ff 00 00       	and    eax,0xffff
  4cc860:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  4cc863:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc86a:	8b 80 20 12 00 00    	mov    eax,DWORD PTR [rax+0x1220]
  4cc870:	c1 f8 10             	sar    eax,0x10
  4cc873:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  4cc876:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  4cc87d:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4cc880:	3b 45 b8             	cmp    eax,DWORD PTR [rbp-0x48]
  4cc883:	7e 1d                	jle    4cc8a2
  4cc885:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4cc888:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  4cc88b:	89 d1                	mov    ecx,edx
  4cc88d:	29 c1                	sub    ecx,eax
  4cc88f:	89 c8                	mov    eax,ecx
  4cc891:	89 c7                	mov    edi,eax
  4cc893:	e8 2e 60 a9 00       	call   f628c6
  4cc898:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  4cc89b:	01 d0                	add    eax,edx
  4cc89d:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  4cc8a0:	eb 06                	jmp    4cc8a8
  4cc8a2:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4cc8a5:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  4cc8a8:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc8af:	48 8b 80 18 12 00 00 	mov    rax,QWORD PTR [rax+0x1218]
  4cc8b6:	48 85 c0             	test   rax,rax
  4cc8b9:	0f 84 89 00 00 00    	je     4cc948
  4cc8bf:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  4cc8c6:	eb 73                	jmp    4cc93b
  4cc8c8:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  4cc8cd:	74 1d                	je     4cc8ec
  4cc8cf:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4cc8d3:	48 05 38 68 00 00    	add    rax,0x6838
  4cc8d9:	48 89 c7             	mov    rdi,rax
  4cc8dc:	e8 07 d8 5d 00       	call   aaa0e8
  4cc8e1:	85 c0                	test   eax,eax
  4cc8e3:	75 07                	jne    4cc8ec
  4cc8e5:	b8 01 00 00 00       	mov    eax,0x1
  4cc8ea:	eb 05                	jmp    4cc8f1
  4cc8ec:	b8 00 00 00 00       	mov    eax,0x0
  4cc8f1:	84 c0                	test   al,al
  4cc8f3:	74 42                	je     4cc937
  4cc8f5:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc8fc:	48 8b 98 18 12 00 00 	mov    rbx,QWORD PTR [rax+0x1218]
  4cc903:	8b 8d 38 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xc8]
  4cc909:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  4cc90f:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc916:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  4cc919:	8b 75 a4             	mov    esi,DWORD PTR [rbp-0x5c]
  4cc91c:	41 89 f1             	mov    r9d,esi
  4cc91f:	49 89 d8             	mov    r8,rbx
  4cc922:	89 c6                	mov    esi,eax
  4cc924:	48 8b 05 9d 1b 9c 01 	mov    rax,QWORD PTR [rip+0x19c1b9d]        # 1e8e4c8
  4cc92b:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  4cc932:	e8 a5 db 2a 00       	call   77a4dc
  4cc937:	83 45 c4 01          	add    DWORD PTR [rbp-0x3c],0x1
  4cc93b:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  4cc93e:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  4cc941:	0f 9c c0             	setl   al
  4cc944:	84 c0                	test   al,al
  4cc946:	75 80                	jne    4cc8c8
