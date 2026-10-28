
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005b880c:
  5b880c:	55                   	push   rbp
  5b880d:	48 89 e5             	mov    rbp,rsp
  5b8810:	53                   	push   rbx
  5b8811:	48 81 ec 08 01 00 00 	sub    rsp,0x108
  5b8818:	48 89 bd 18 ff ff ff 	mov    QWORD PTR [rbp-0xe8],rdi
  5b881f:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8826:	8b 80 fc 12 00 00    	mov    eax,DWORD PTR [rax+0x12fc]
  5b882c:	25 ff ff 00 00       	and    eax,0xffff
  5b8831:	89 85 38 ff ff ff    	mov    DWORD PTR [rbp-0xc8],eax
  5b8837:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b883e:	8b 80 fc 12 00 00    	mov    eax,DWORD PTR [rax+0x12fc]
  5b8844:	c1 f8 10             	sar    eax,0x10
  5b8847:	25 ff 00 00 00       	and    eax,0xff
  5b884c:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  5b8852:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8859:	48 89 c7             	mov    rdi,rax
  5b885c:	e8 33 73 04 00       	call   5ffb94
  5b8861:	48 89 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rax
  5b8868:	48 83 bd 40 ff ff ff 	cmp    QWORD PTR [rbp-0xc0],0x0
  5b886f:	00 
  5b8870:	74 27                	je     5b8899
  5b8872:	8b 8d 38 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xc8]
  5b8878:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  5b887f:	ba 00 00 00 00       	mov    edx,0x0
  5b8884:	89 ce                	mov    esi,ecx
  5b8886:	48 89 c7             	mov    rdi,rax
  5b8889:	e8 b4 37 f3 ff       	call   4ec042
  5b888e:	85 c0                	test   eax,eax
  5b8890:	75 07                	jne    5b8899
  5b8892:	b8 01 00 00 00       	mov    eax,0x1
  5b8897:	eb 05                	jmp    5b889e
  5b8899:	b8 00 00 00 00       	mov    eax,0x0
  5b889e:	84 c0                	test   al,al
  5b88a0:	74 0a                	je     5b88ac
  5b88a2:	b8 00 00 00 00       	mov    eax,0x0
  5b88a7:	e9 02 17 00 00       	jmp    5b9fae
  5b88ac:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b88b2:	8b 8d 38 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xc8]
  5b88b8:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b88bf:	89 ce                	mov    esi,ecx
  5b88c1:	48 89 c7             	mov    rdi,rax
  5b88c4:	e8 ed 73 00 00       	call   5bfcb6
  5b88c9:	85 c0                	test   eax,eax
  5b88cb:	0f 94 c0             	sete   al
  5b88ce:	84 c0                	test   al,al
  5b88d0:	74 0a                	je     5b88dc
  5b88d2:	b8 00 00 00 00       	mov    eax,0x0
  5b88d7:	e9 d2 16 00 00       	jmp    5b9fae
  5b88dc:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b88e3:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b88e9:	be 77 01 00 00       	mov    esi,0x177
  5b88ee:	48 89 c7             	mov    rdi,rax
  5b88f1:	e8 44 bf f1 ff       	call   4d483a
  5b88f6:	85 c0                	test   eax,eax
  5b88f8:	0f 9f c0             	setg   al
  5b88fb:	84 c0                	test   al,al
  5b88fd:	0f 84 2d 01 00 00    	je     5b8a30
  5b8903:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b890a:	c7 80 cc 18 00 00 00 	mov    DWORD PTR [rax+0x18cc],0x0
  5b8911:	00 00 00 
  5b8914:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b891b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b8921:	be 77 01 00 00       	mov    esi,0x177
  5b8926:	48 89 c7             	mov    rdi,rax
  5b8929:	e8 0c bf f1 ff       	call   4d483a
  5b892e:	48 8b 95 18 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe8]
  5b8935:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5b893c:	b9 00 00 00 00       	mov    ecx,0x0
  5b8941:	89 c2                	mov    edx,eax
  5b8943:	be 7a 01 00 00       	mov    esi,0x17a
  5b8948:	48 89 df             	mov    rdi,rbx
  5b894b:	e8 90 22 05 00       	call   60abe0
  5b8950:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8957:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b895d:	be 9a 00 00 00       	mov    esi,0x9a
  5b8962:	48 89 c7             	mov    rdi,rax
  5b8965:	e8 d0 be f1 ff       	call   4d483a
  5b896a:	89 c3                	mov    ebx,eax
  5b896c:	c1 e3 08             	shl    ebx,0x8
  5b896f:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8976:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b897c:	be 99 00 00 00       	mov    esi,0x99
  5b8981:	48 89 c7             	mov    rdi,rax
  5b8984:	e8 b1 be f1 ff       	call   4d483a
  5b8989:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b898c:	89 45 90             	mov    DWORD PTR [rbp-0x70],eax
  5b898f:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8996:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b899c:	48 89 c7             	mov    rdi,rax
  5b899f:	e8 80 1e 05 00       	call   60a824
  5b89a4:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b89ab:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b89b1:	be 9a 00 00 00       	mov    esi,0x9a
  5b89b6:	48 89 c7             	mov    rdi,rax
  5b89b9:	e8 7c be f1 ff       	call   4d483a
  5b89be:	89 c3                	mov    ebx,eax
  5b89c0:	c1 e3 08             	shl    ebx,0x8
  5b89c3:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b89ca:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b89d0:	be 99 00 00 00       	mov    esi,0x99
  5b89d5:	48 89 c7             	mov    rdi,rax
  5b89d8:	e8 5d be f1 ff       	call   4d483a
  5b89dd:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b89e0:	89 45 94             	mov    DWORD PTR [rbp-0x6c],eax
  5b89e3:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  5b89e6:	3b 45 90             	cmp    eax,DWORD PTR [rbp-0x70]
  5b89e9:	74 45                	je     5b8a30
  5b89eb:	66 c7 85 20 ff ff ff 	mov    WORD PTR [rbp-0xe0],0x2c
  5b89f2:	2c 00 
  5b89f4:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  5b89f7:	66 89 85 22 ff ff ff 	mov    WORD PTR [rbp-0xde],ax
  5b89fe:	48 8b 95 18 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe8]
  5b8a05:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  5b8a0c:	41 b8 01 00 00 00    	mov    r8d,0x1
  5b8a12:	48 89 d1             	mov    rcx,rdx
  5b8a15:	ba 01 00 00 00       	mov    edx,0x1
  5b8a1a:	48 89 c6             	mov    rsi,rax
  5b8a1d:	48 8b 05 c4 3f 8d 01 	mov    rax,QWORD PTR [rip+0x18d3fc4]        # 1e8c9e8
  5b8a24:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b8a2b:	e8 32 38 09 00       	call   64c262
  5b8a30:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8a37:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8a3e:	98                   	cwde
  5b8a3f:	89 85 38 ff ff ff    	mov    DWORD PTR [rbp-0xc8],eax
  5b8a45:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8a4c:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b8a53:	0f be c0             	movsx  eax,al
  5b8a56:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  5b8a5c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8a63:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b8a6a:	0f be d0             	movsx  edx,al
  5b8a6d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8a74:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8a7b:	98                   	cwde
  5b8a7c:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b8a82:	b9 00 00 00 00       	mov    ecx,0x0
  5b8a87:	89 c6                	mov    esi,eax
  5b8a89:	48 8b 05 90 4e 8d 01 	mov    rax,QWORD PTR [rip+0x18d4e90]        # 1e8d920
  5b8a90:	48 89 c7             	mov    rdi,rax
  5b8a93:	e8 a8 76 10 00       	call   6c0140
  5b8a98:	48 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rax
  5b8a9f:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  5b8aa6:	00 
  5b8aa7:	75 0a                	jne    5b8ab3
  5b8aa9:	b8 00 00 00 00       	mov    eax,0x0
  5b8aae:	e9 fb 14 00 00       	jmp    5b9fae
  5b8ab3:	c7 85 54 ff ff ff 00 	mov    DWORD PTR [rbp-0xac],0x0
  5b8aba:	00 00 00 
  5b8abd:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  5b8ac3:	0f b6 d0             	movzx  edx,al
  5b8ac6:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8acd:	89 d6                	mov    esi,edx
  5b8acf:	48 89 c7             	mov    rdi,rax
  5b8ad2:	e8 c5 eb 01 00       	call   5d769c
  5b8ad7:	48 c7 85 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],0x0
  5b8ade:	00 00 00 00 
  5b8ae2:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8ae9:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5b8aef:	83 f8 ff             	cmp    eax,0xffffffff
  5b8af2:	75 6d                	jne    5b8b61
  5b8af4:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8afb:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5b8b01:	89 c1                	mov    ecx,eax
  5b8b03:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8b0a:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5b8b0d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8b14:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5b8b17:	89 c6                	mov    esi,eax
  5b8b19:	48 8b 05 c8 3e 8d 01 	mov    rax,QWORD PTR [rip+0x18d3ec8]        # 1e8c9e8
  5b8b20:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5b8b27:	e8 de 88 08 00       	call   64140a
  5b8b2c:	89 45 98             	mov    DWORD PTR [rbp-0x68],eax
  5b8b2f:	83 7d 98 00          	cmp    DWORD PTR [rbp-0x68],0x0
  5b8b33:	7f 0a                	jg     5b8b3f
  5b8b35:	b8 00 00 00 00       	mov    eax,0x0
  5b8b3a:	e9 6f 14 00 00       	jmp    5b9fae
  5b8b3f:	48 8b 05 82 59 8d 01 	mov    rax,QWORD PTR [rip+0x18d5982]        # 1e8e4c8
  5b8b46:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b8b4d:	8b 55 98             	mov    edx,DWORD PTR [rbp-0x68]
  5b8b50:	89 d6                	mov    esi,edx
  5b8b52:	48 89 c7             	mov    rdi,rax
  5b8b55:	e8 d4 28 f0 ff       	call   4bb42e
  5b8b5a:	48 89 85 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rax
  5b8b61:	48 c7 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],0x0
  5b8b68:	00 00 00 00 
  5b8b6c:	48 c7 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],0x0
  5b8b73:	00 00 00 00 
  5b8b77:	48 83 bd 58 ff ff ff 	cmp    QWORD PTR [rbp-0xa8],0x0
  5b8b7e:	00 
  5b8b7f:	74 1a                	je     5b8b9b
  5b8b81:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b8b88:	48 89 c7             	mov    rdi,rax
  5b8b8b:	e8 5e 13 f0 ff       	call   4b9eee
  5b8b90:	85 c0                	test   eax,eax
  5b8b92:	74 07                	je     5b8b9b
  5b8b94:	b8 01 00 00 00       	mov    eax,0x1
  5b8b99:	eb 05                	jmp    5b8ba0
  5b8b9b:	b8 00 00 00 00       	mov    eax,0x0
  5b8ba0:	84 c0                	test   al,al
  5b8ba2:	74 30                	je     5b8bd4
  5b8ba4:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b8bab:	48 89 c7             	mov    rdi,rax
  5b8bae:	e8 55 13 f0 ff       	call   4b9f08
  5b8bb3:	89 c2                	mov    edx,eax
  5b8bb5:	48 8b 05 0c 59 8d 01 	mov    rax,QWORD PTR [rip+0x18d590c]        # 1e8e4c8
  5b8bbc:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5b8bc3:	89 d6                	mov    esi,edx
  5b8bc5:	48 89 c7             	mov    rdi,rax
  5b8bc8:	e8 6f c3 f1 ff       	call   4d4f3c
  5b8bcd:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  5b8bd4:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8bdb:	48 89 c7             	mov    rdi,rax
  5b8bde:	e8 0b 13 f0 ff       	call   4b9eee
  5b8be3:	85 c0                	test   eax,eax
  5b8be5:	0f 95 c0             	setne  al
  5b8be8:	84 c0                	test   al,al
  5b8bea:	74 30                	je     5b8c1c
  5b8bec:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8bf3:	48 89 c7             	mov    rdi,rax
  5b8bf6:	e8 0d 13 f0 ff       	call   4b9f08
  5b8bfb:	89 c2                	mov    edx,eax
  5b8bfd:	48 8b 05 c4 58 8d 01 	mov    rax,QWORD PTR [rip+0x18d58c4]        # 1e8e4c8
  5b8c04:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5b8c0b:	89 d6                	mov    esi,edx
  5b8c0d:	48 89 c7             	mov    rdi,rax
  5b8c10:	e8 27 c3 f1 ff       	call   4d4f3c
  5b8c15:	48 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rax
  5b8c1c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8c23:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5b8c2a:	84 c0                	test   al,al
  5b8c2c:	75 3c                	jne    5b8c6a
  5b8c2e:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8c35:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5b8c38:	0f be c8             	movsx  ecx,al
  5b8c3b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8c42:	ba 01 00 00 00       	mov    edx,0x1
  5b8c47:	89 ce                	mov    esi,ecx
  5b8c49:	48 89 c7             	mov    rdi,rax
  5b8c4c:	e8 c1 e9 01 00       	call   5d7612
  5b8c51:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8c58:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5b8c5b:	89 c2                	mov    edx,eax
  5b8c5d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8c64:	88 90 43 14 00 00    	mov    BYTE PTR [rax+0x1443],dl
  5b8c6a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b8c71:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b8c74:	48 83 c0 10          	add    rax,0x10
  5b8c78:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b8c7b:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  5b8c82:	be 04 00 00 00       	mov    esi,0x4
  5b8c87:	48 89 d7             	mov    rdi,rdx
  5b8c8a:	ff d0                	call   rax
  5b8c8c:	89 85 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],eax
  5b8c92:	83 bd 74 ff ff ff 08 	cmp    DWORD PTR [rbp-0x8c],0x8
  5b8c99:	75 17                	jne    5b8cb2
  5b8c9b:	48 8b 05 26 58 8d 01 	mov    rax,QWORD PTR [rip+0x18d5826]        # 1e8e4c8
  5b8ca2:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5b8ca5:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8cac:	89 90 dc 18 00 00    	mov    DWORD PTR [rax+0x18dc],edx
  5b8cb2:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8cb9:	48 89 c7             	mov    rdi,rax
  5b8cbc:	e8 2d 12 f0 ff       	call   4b9eee
  5b8cc1:	85 c0                	test   eax,eax
  5b8cc3:	0f 95 c0             	setne  al
  5b8cc6:	84 c0                	test   al,al
  5b8cc8:	0f 84 e8 02 00 00    	je     5b8fb6
  5b8cce:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8cd5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b8cdb:	be c1 00 00 00       	mov    esi,0xc1
  5b8ce0:	48 89 c7             	mov    rdi,rax
  5b8ce3:	e8 52 bb f1 ff       	call   4d483a
  5b8ce8:	83 e0 08             	and    eax,0x8
  5b8ceb:	85 c0                	test   eax,eax
  5b8ced:	75 2a                	jne    5b8d19
  5b8cef:	83 bd 74 ff ff ff 31 	cmp    DWORD PTR [rbp-0x8c],0x31
  5b8cf6:	7e 09                	jle    5b8d01
  5b8cf8:	83 bd 74 ff ff ff 32 	cmp    DWORD PTR [rbp-0x8c],0x32
  5b8cff:	7e 18                	jle    5b8d19
  5b8d01:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8d08:	8b 80 00 13 00 00    	mov    eax,DWORD PTR [rax+0x1300]
  5b8d0e:	85 c0                	test   eax,eax
  5b8d10:	74 07                	je     5b8d19
  5b8d12:	b8 01 00 00 00       	mov    eax,0x1
  5b8d17:	eb 05                	jmp    5b8d1e
  5b8d19:	b8 00 00 00 00       	mov    eax,0x0
  5b8d1e:	84 c0                	test   al,al
  5b8d20:	0f 84 c4 02 00 00    	je     5b8fea
  5b8d26:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8d2d:	8b 80 00 13 00 00    	mov    eax,DWORD PTR [rax+0x1300]
  5b8d33:	88 45 9e             	mov    BYTE PTR [rbp-0x62],al
  5b8d36:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8d3d:	8b 80 00 13 00 00    	mov    eax,DWORD PTR [rax+0x1300]
  5b8d43:	c1 f8 08             	sar    eax,0x8
  5b8d46:	88 45 9f             	mov    BYTE PTR [rbp-0x61],al
  5b8d49:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8d50:	0f b6 80 40 14 00 00 	movzx  eax,BYTE PTR [rax+0x1440]
  5b8d57:	3a 45 9e             	cmp    al,BYTE PTR [rbp-0x62]
  5b8d5a:	0f 85 da 00 00 00    	jne    5b8e3a
  5b8d60:	80 7d 9f 14          	cmp    BYTE PTR [rbp-0x61],0x14
  5b8d64:	77 17                	ja     5b8d7d
  5b8d66:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8d6d:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5b8d74:	3a 45 9f             	cmp    al,BYTE PTR [rbp-0x61]
  5b8d77:	0f 86 89 00 00 00    	jbe    5b8e06
  5b8d7d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8d84:	be 00 00 00 00       	mov    esi,0x0
  5b8d89:	48 89 c7             	mov    rdi,rax
  5b8d8c:	e8 c9 53 01 00       	call   5ce15a
  5b8d91:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8d98:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8d9f:	98                   	cwde
  5b8da0:	89 c6                	mov    esi,eax
  5b8da2:	48 8b 05 77 4b 8d 01 	mov    rax,QWORD PTR [rip+0x18d4b77]        # 1e8d920
  5b8da9:	48 89 c7             	mov    rdi,rax
  5b8dac:	e8 9f e4 01 00       	call   5d7250
  5b8db1:	83 f8 0a             	cmp    eax,0xa
  5b8db4:	0f 94 c0             	sete   al
  5b8db7:	84 c0                	test   al,al
  5b8db9:	74 41                	je     5b8dfc
  5b8dbb:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8dc2:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8dc9:	48 0f bf c0          	movsx  rax,ax
  5b8dcd:	48 89 c2             	mov    rdx,rax
  5b8dd0:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8dd7:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b8dde:	41 b9 01 00 00 00    	mov    r9d,0x1
  5b8de4:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b8dea:	b9 00 00 00 00       	mov    ecx,0x0
  5b8def:	be 08 00 00 00       	mov    esi,0x8
  5b8df4:	48 89 c7             	mov    rdi,rax
  5b8df7:	e8 b4 23 ff ff       	call   5ab1b0
  5b8dfc:	b8 00 00 00 00       	mov    eax,0x0
  5b8e01:	e9 a8 11 00 00       	jmp    5b9fae
  5b8e06:	80 7d 9f 09          	cmp    BYTE PTR [rbp-0x61],0x9
  5b8e0a:	76 14                	jbe    5b8e20
  5b8e0c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8e13:	be 00 00 00 00       	mov    esi,0x0
  5b8e18:	48 89 c7             	mov    rdi,rax
  5b8e1b:	e8 3a 53 01 00       	call   5ce15a
  5b8e20:	0f b6 55 9f          	movzx  edx,BYTE PTR [rbp-0x61]
  5b8e24:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8e2b:	89 d6                	mov    esi,edx
  5b8e2d:	48 89 c7             	mov    rdi,rax
  5b8e30:	e8 73 e7 01 00       	call   5d75a8
  5b8e35:	e9 b0 01 00 00       	jmp    5b8fea
  5b8e3a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8e41:	0f b6 80 43 14 00 00 	movzx  eax,BYTE PTR [rax+0x1443]
  5b8e48:	3a 45 9e             	cmp    al,BYTE PTR [rbp-0x62]
  5b8e4b:	0f 85 dc 00 00 00    	jne    5b8f2d
  5b8e51:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8e58:	0f b6 80 44 14 00 00 	movzx  eax,BYTE PTR [rax+0x1444]
  5b8e5f:	83 f0 01             	xor    eax,0x1
  5b8e62:	84 c0                	test   al,al
  5b8e64:	0f 84 89 00 00 00    	je     5b8ef3
  5b8e6a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8e71:	be 01 00 00 00       	mov    esi,0x1
  5b8e76:	48 89 c7             	mov    rdi,rax
  5b8e79:	e8 dc 52 01 00       	call   5ce15a
  5b8e7e:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8e85:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8e8c:	98                   	cwde
  5b8e8d:	89 c6                	mov    esi,eax
  5b8e8f:	48 8b 05 8a 4a 8d 01 	mov    rax,QWORD PTR [rip+0x18d4a8a]        # 1e8d920
  5b8e96:	48 89 c7             	mov    rdi,rax
  5b8e99:	e8 b2 e3 01 00       	call   5d7250
  5b8e9e:	83 f8 0a             	cmp    eax,0xa
  5b8ea1:	0f 94 c0             	sete   al
  5b8ea4:	84 c0                	test   al,al
  5b8ea6:	74 41                	je     5b8ee9
  5b8ea8:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8eaf:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8eb6:	48 0f bf c0          	movsx  rax,ax
  5b8eba:	48 89 c2             	mov    rdx,rax
  5b8ebd:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8ec4:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b8ecb:	41 b9 01 00 00 00    	mov    r9d,0x1
  5b8ed1:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b8ed7:	b9 00 00 00 00       	mov    ecx,0x0
  5b8edc:	be 08 00 00 00       	mov    esi,0x8
  5b8ee1:	48 89 c7             	mov    rdi,rax
  5b8ee4:	e8 c7 22 ff ff       	call   5ab1b0
  5b8ee9:	b8 00 00 00 00       	mov    eax,0x0
  5b8eee:	e9 bb 10 00 00       	jmp    5b9fae
  5b8ef3:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8efa:	0f b6 80 43 14 00 00 	movzx  eax,BYTE PTR [rax+0x1443]
  5b8f01:	0f be c8             	movsx  ecx,al
  5b8f04:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8f0b:	ba 01 00 00 00       	mov    edx,0x1
  5b8f10:	89 ce                	mov    esi,ecx
  5b8f12:	48 89 c7             	mov    rdi,rax
  5b8f15:	e8 f8 e6 01 00       	call   5d7612
  5b8f1a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8f21:	c6 80 44 14 00 00 00 	mov    BYTE PTR [rax+0x1444],0x0
  5b8f28:	e9 bd 00 00 00       	jmp    5b8fea
  5b8f2d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8f34:	be 00 00 00 00       	mov    esi,0x0
  5b8f39:	48 89 c7             	mov    rdi,rax
  5b8f3c:	e8 19 52 01 00       	call   5ce15a
  5b8f41:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8f48:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8f4f:	98                   	cwde
  5b8f50:	89 c6                	mov    esi,eax
  5b8f52:	48 8b 05 c7 49 8d 01 	mov    rax,QWORD PTR [rip+0x18d49c7]        # 1e8d920
  5b8f59:	48 89 c7             	mov    rdi,rax
  5b8f5c:	e8 ef e2 01 00       	call   5d7250
  5b8f61:	83 f8 0a             	cmp    eax,0xa
  5b8f64:	0f 94 c0             	sete   al
  5b8f67:	84 c0                	test   al,al
  5b8f69:	74 41                	je     5b8fac
  5b8f6b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8f72:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8f79:	48 0f bf c0          	movsx  rax,ax
  5b8f7d:	48 89 c2             	mov    rdx,rax
  5b8f80:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8f87:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b8f8e:	41 b9 01 00 00 00    	mov    r9d,0x1
  5b8f94:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b8f9a:	b9 00 00 00 00       	mov    ecx,0x0
  5b8f9f:	be 08 00 00 00       	mov    esi,0x8
  5b8fa4:	48 89 c7             	mov    rdi,rax
  5b8fa7:	e8 04 22 ff ff       	call   5ab1b0
  5b8fac:	b8 00 00 00 00       	mov    eax,0x0
  5b8fb1:	e9 f8 0f 00 00       	jmp    5b9fae
  5b8fb6:	48 8b 05 ab 4f 8d 01 	mov    rax,QWORD PTR [rip+0x18d4fab]        # 1e8df68
  5b8fbd:	48 89 c7             	mov    rdi,rax
  5b8fc0:	e8 c5 ba f1 ff       	call   4d4a8a
  5b8fc5:	89 c7                	mov    edi,eax
  5b8fc7:	e8 cc 31 e9 ff       	call   44c198
  5b8fcc:	e8 17 2f e9 ff       	call   44bee8
  5b8fd1:	0f be c8             	movsx  ecx,al
  5b8fd4:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8fdb:	ba 01 00 00 00       	mov    edx,0x1
  5b8fe0:	89 ce                	mov    esi,ecx
  5b8fe2:	48 89 c7             	mov    rdi,rax
  5b8fe5:	e8 28 e6 01 00       	call   5d7612
  5b8fea:	83 bd 74 ff ff ff 00 	cmp    DWORD PTR [rbp-0x8c],0x0
  5b8ff1:	0f 84 f8 00 00 00    	je     5b90ef
  5b8ff7:	83 bd 74 ff ff ff 03 	cmp    DWORD PTR [rbp-0x8c],0x3
  5b8ffe:	0f 84 eb 00 00 00    	je     5b90ef
  5b9004:	83 bd 74 ff ff ff 19 	cmp    DWORD PTR [rbp-0x8c],0x19
  5b900b:	0f 84 de 00 00 00    	je     5b90ef
  5b9011:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9018:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b901e:	be 97 00 00 00       	mov    esi,0x97
  5b9023:	48 89 c7             	mov    rdi,rax
  5b9026:	e8 0f b8 f1 ff       	call   4d483a
  5b902b:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  5b902e:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  5b9032:	7e 28                	jle    5b905c
  5b9034:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  5b9037:	89 c2                	mov    edx,eax
  5b9039:	f7 da                	neg    edx
  5b903b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9042:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9048:	b9 00 00 00 00       	mov    ecx,0x0
  5b904d:	be 97 00 00 00       	mov    esi,0x97
  5b9052:	48 89 c7             	mov    rdi,rax
  5b9055:	e8 86 1b 05 00       	call   60abe0
  5b905a:	eb 24                	jmp    5b9080
  5b905c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9063:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9069:	b9 00 00 00 00       	mov    ecx,0x0
  5b906e:	ba 00 00 00 00       	mov    edx,0x0
  5b9073:	be 97 00 00 00       	mov    esi,0x97
  5b9078:	48 89 c7             	mov    rdi,rax
  5b907b:	e8 60 1b 05 00       	call   60abe0
  5b9080:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9087:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b908d:	be 98 00 00 00       	mov    esi,0x98
  5b9092:	48 89 c7             	mov    rdi,rax
  5b9095:	e8 a0 b7 f1 ff       	call   4d483a
  5b909a:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  5b909d:	83 7d a4 00          	cmp    DWORD PTR [rbp-0x5c],0x0
  5b90a1:	7e 28                	jle    5b90cb
  5b90a3:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  5b90a6:	89 c2                	mov    edx,eax
  5b90a8:	f7 da                	neg    edx
  5b90aa:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b90b1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b90b7:	b9 00 00 00 00       	mov    ecx,0x0
  5b90bc:	be 98 00 00 00       	mov    esi,0x98
  5b90c1:	48 89 c7             	mov    rdi,rax
  5b90c4:	e8 17 1b 05 00       	call   60abe0
  5b90c9:	eb 24                	jmp    5b90ef
  5b90cb:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b90d2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b90d8:	b9 00 00 00 00       	mov    ecx,0x0
  5b90dd:	ba 00 00 00 00       	mov    edx,0x0
  5b90e2:	be 98 00 00 00       	mov    esi,0x98
  5b90e7:	48 89 c7             	mov    rdi,rax
  5b90ea:	e8 f1 1a 05 00       	call   60abe0
  5b90ef:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b90f6:	48 05 c4 13 00 00    	add    rax,0x13c4
  5b90fc:	48 89 c7             	mov    rdi,rax
  5b90ff:	e8 02 de 01 00       	call   5d6f06
  5b9104:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b910b:	c6 80 a0 13 00 00 00 	mov    BYTE PTR [rax+0x13a0],0x0
  5b9112:	83 bd 74 ff ff ff 06 	cmp    DWORD PTR [rbp-0x8c],0x6
  5b9119:	75 14                	jne    5b912f
  5b911b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9122:	48 89 c7             	mov    rdi,rax
  5b9125:	e8 76 13 00 00       	call   5ba4a0
  5b912a:	e9 7f 0e 00 00       	jmp    5b9fae
  5b912f:	83 bd 74 ff ff ff 07 	cmp    DWORD PTR [rbp-0x8c],0x7
  5b9136:	74 09                	je     5b9141
  5b9138:	83 bd 74 ff ff ff 0e 	cmp    DWORD PTR [rbp-0x8c],0xe
  5b913f:	75 14                	jne    5b9155
  5b9141:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9148:	48 89 c7             	mov    rdi,rax
  5b914b:	e8 e4 13 00 00       	call   5ba534
  5b9150:	e9 59 0e 00 00       	jmp    5b9fae
  5b9155:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b915c:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9163:	98                   	cwde
  5b9164:	89 c6                	mov    esi,eax
  5b9166:	48 8b 05 b3 47 8d 01 	mov    rax,QWORD PTR [rip+0x18d47b3]        # 1e8d920
  5b916d:	48 89 c7             	mov    rdi,rax
  5b9170:	e8 db e0 01 00       	call   5d7250
  5b9175:	83 f8 0b             	cmp    eax,0xb
  5b9178:	74 3e                	je     5b91b8
  5b917a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9181:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9188:	98                   	cwde
  5b9189:	89 c6                	mov    esi,eax
  5b918b:	48 8b 05 8e 47 8d 01 	mov    rax,QWORD PTR [rip+0x18d478e]        # 1e8d920
  5b9192:	48 89 c7             	mov    rdi,rax
  5b9195:	e8 b6 e0 01 00       	call   5d7250
  5b919a:	83 f8 0d             	cmp    eax,0xd
  5b919d:	74 19                	je     5b91b8
  5b919f:	83 bd 74 ff ff ff 31 	cmp    DWORD PTR [rbp-0x8c],0x31
  5b91a6:	7e 09                	jle    5b91b1
  5b91a8:	83 bd 74 ff ff ff 32 	cmp    DWORD PTR [rbp-0x8c],0x32
  5b91af:	7e 07                	jle    5b91b8
  5b91b1:	b8 01 00 00 00       	mov    eax,0x1
  5b91b6:	eb 05                	jmp    5b91bd
  5b91b8:	b8 00 00 00 00       	mov    eax,0x0
  5b91bd:	84 c0                	test   al,al
  5b91bf:	0f 84 18 01 00 00    	je     5b92dd
  5b91c5:	48 8b 05 fc 52 8d 01 	mov    rax,QWORD PTR [rip+0x18d52fc]        # 1e8e4c8
  5b91cc:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5b91cf:	89 c2                	mov    edx,eax
  5b91d1:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b91d8:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b91df:	98                   	cwde
  5b91e0:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b91e7:	48 81 c1 d8 14 00 00 	add    rcx,0x14d8
  5b91ee:	89 c6                	mov    esi,eax
  5b91f0:	48 89 cf             	mov    rdi,rcx
  5b91f3:	e8 3a c2 0f 00       	call   6b5432
  5b91f8:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  5b91fb:	83 7d a8 00          	cmp    DWORD PTR [rbp-0x58],0x0
  5b91ff:	7e 0a                	jle    5b920b
  5b9201:	b8 00 00 00 00       	mov    eax,0x0
  5b9206:	e9 a3 0d 00 00       	jmp    5b9fae
  5b920b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9212:	48 8d b0 f8 12 00 00 	lea    rsi,[rax+0x12f8]
  5b9219:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9220:	48 8d 88 f4 12 00 00 	lea    rcx,[rax+0x12f4]
  5b9227:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b922e:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5b9231:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b9237:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b923e:	49 89 f0             	mov    r8,rsi
  5b9241:	89 de                	mov    esi,ebx
  5b9243:	48 89 c7             	mov    rdi,rax
  5b9246:	e8 2b 75 0e 00       	call   6a0776
  5b924b:	85 c0                	test   eax,eax
  5b924d:	0f 94 c0             	sete   al
  5b9250:	84 c0                	test   al,al
  5b9252:	74 0a                	je     5b925e
  5b9254:	b8 00 00 00 00       	mov    eax,0x0
  5b9259:	e9 50 0d 00 00       	jmp    5b9fae
  5b925e:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9265:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5b926b:	83 f8 ff             	cmp    eax,0xffffffff
  5b926e:	75 6d                	jne    5b92dd
  5b9270:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9277:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5b927d:	89 c1                	mov    ecx,eax
  5b927f:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9286:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5b9289:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9290:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5b9293:	89 c6                	mov    esi,eax
  5b9295:	48 8b 05 4c 37 8d 01 	mov    rax,QWORD PTR [rip+0x18d374c]        # 1e8c9e8
  5b929c:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5b92a3:	e8 62 81 08 00       	call   64140a
  5b92a8:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  5b92ab:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  5b92af:	7f 0a                	jg     5b92bb
  5b92b1:	b8 00 00 00 00       	mov    eax,0x0
  5b92b6:	e9 f3 0c 00 00       	jmp    5b9fae
  5b92bb:	48 8b 05 06 52 8d 01 	mov    rax,QWORD PTR [rip+0x18d5206]        # 1e8e4c8
  5b92c2:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b92c9:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  5b92cc:	89 d6                	mov    esi,edx
  5b92ce:	48 89 c7             	mov    rdi,rax
  5b92d1:	e8 58 21 f0 ff       	call   4bb42e
  5b92d6:	48 89 85 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rax
  5b92dd:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b92e4:	48 89 c7             	mov    rdi,rax
  5b92e7:	e8 02 0c f0 ff       	call   4b9eee
  5b92ec:	85 c0                	test   eax,eax
  5b92ee:	0f 95 c0             	setne  al
  5b92f1:	84 c0                	test   al,al
  5b92f3:	0f 84 4a 03 00 00    	je     5b9643
  5b92f9:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b9300:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9303:	48 83 c0 18          	add    rax,0x18
  5b9307:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b930a:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b9310:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  5b9317:	be 07 00 00 00       	mov    esi,0x7
  5b931c:	48 89 cf             	mov    rdi,rcx
  5b931f:	ff d0                	call   rax
  5b9321:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  5b9324:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  5b9328:	0f 84 ee 00 00 00    	je     5b941c
  5b932e:	c6 45 b7 01          	mov    BYTE PTR [rbp-0x49],0x1
  5b9332:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  5b9336:	79 07                	jns    5b933f
  5b9338:	f7 5d b0             	neg    DWORD PTR [rbp-0x50]
  5b933b:	c6 45 b7 00          	mov    BYTE PTR [rbp-0x49],0x0
  5b933f:	80 7d b7 00          	cmp    BYTE PTR [rbp-0x49],0x0
  5b9343:	74 17                	je     5b935c
  5b9345:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b934c:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5b9353:	66 85 c0             	test   ax,ax
  5b9356:	7e 04                	jle    5b935c
  5b9358:	c6 45 b7 00          	mov    BYTE PTR [rbp-0x49],0x0
  5b935c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9363:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9369:	be 0f 01 00 00       	mov    esi,0x10f
  5b936e:	48 89 c7             	mov    rdi,rax
  5b9371:	e8 c4 b4 f1 ff       	call   4d483a
  5b9376:	01 45 b0             	add    DWORD PTR [rbp-0x50],eax
  5b9379:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9380:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9386:	be be 00 00 00       	mov    esi,0xbe
  5b938b:	48 89 c7             	mov    rdi,rax
  5b938e:	e8 a7 b4 f1 ff       	call   4d483a
  5b9393:	3b 45 b0             	cmp    eax,DWORD PTR [rbp-0x50]
  5b9396:	0f 9c c0             	setl   al
  5b9399:	84 c0                	test   al,al
  5b939b:	74 1d                	je     5b93ba
  5b939d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b93a4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b93aa:	be be 00 00 00       	mov    esi,0xbe
  5b93af:	48 89 c7             	mov    rdi,rax
  5b93b2:	e8 83 b4 f1 ff       	call   4d483a
  5b93b7:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  5b93ba:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b93c1:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5b93c8:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5b93cb:	b9 00 00 00 00       	mov    ecx,0x0
  5b93d0:	89 c2                	mov    edx,eax
  5b93d2:	be bc 00 00 00       	mov    esi,0xbc
  5b93d7:	48 89 df             	mov    rdi,rbx
  5b93da:	e8 01 18 05 00       	call   60abe0
  5b93df:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b93e6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b93ec:	be bd 00 00 00       	mov    esi,0xbd
  5b93f1:	48 89 c7             	mov    rdi,rax
  5b93f4:	e8 41 b4 f1 ff       	call   4d483a
  5b93f9:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  5b93fc:	80 7d b7 00          	cmp    BYTE PTR [rbp-0x49],0x0
  5b9400:	0f 84 3d 02 00 00    	je     5b9643
  5b9406:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  5b9409:	3b 45 b0             	cmp    eax,DWORD PTR [rbp-0x50]
  5b940c:	0f 8c 31 02 00 00    	jl     5b9643
  5b9412:	b8 00 00 00 00       	mov    eax,0x0
  5b9417:	e9 92 0b 00 00       	jmp    5b9fae
  5b941c:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b9423:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9426:	48 83 c0 18          	add    rax,0x18
  5b942a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b942d:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b9433:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  5b943a:	be 02 00 00 00       	mov    esi,0x2
  5b943f:	48 89 cf             	mov    rdi,rcx
  5b9442:	ff d0                	call   rax
  5b9444:	85 c0                	test   eax,eax
  5b9446:	0f 9f c0             	setg   al
  5b9449:	84 c0                	test   al,al
  5b944b:	0f 84 f2 01 00 00    	je     5b9643
  5b9451:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9458:	8b 80 0c 13 00 00    	mov    eax,DWORD PTR [rax+0x130c]
  5b945e:	83 f8 ff             	cmp    eax,0xffffffff
  5b9461:	0f 85 99 00 00 00    	jne    5b9500
  5b9467:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b946e:	8b 80 10 13 00 00    	mov    eax,DWORD PTR [rax+0x1310]
  5b9474:	89 c1                	mov    ecx,eax
  5b9476:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b947d:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5b9480:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9487:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5b948a:	89 c6                	mov    esi,eax
  5b948c:	48 8b 05 55 35 8d 01 	mov    rax,QWORD PTR [rip+0x18d3555]        # 1e8c9e8
  5b9493:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5b949a:	e8 6b 7f 08 00       	call   64140a
  5b949f:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5b94a2:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  5b94a6:	7e 58                	jle    5b9500
  5b94a8:	48 8b 05 19 50 8d 01 	mov    rax,QWORD PTR [rip+0x18d5019]        # 1e8e4c8
  5b94af:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b94b6:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  5b94b9:	89 d6                	mov    esi,edx
  5b94bb:	48 89 c7             	mov    rdi,rax
  5b94be:	e8 6b 1f f0 ff       	call   4bb42e
  5b94c3:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5b94c7:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5b94cc:	74 32                	je     5b9500
  5b94ce:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5b94d2:	48 89 c7             	mov    rdi,rax
  5b94d5:	e8 14 0a f0 ff       	call   4b9eee
  5b94da:	85 c0                	test   eax,eax
  5b94dc:	0f 94 c0             	sete   al
  5b94df:	84 c0                	test   al,al
  5b94e1:	74 1d                	je     5b9500
  5b94e3:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b94ea:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5b94ee:	48 81 c2 f8 0e 00 00 	add    rdx,0xef8
  5b94f5:	48 89 c6             	mov    rsi,rax
  5b94f8:	48 89 d7             	mov    rdi,rdx
  5b94fb:	e8 ae 27 fd ff       	call   58bcae
  5b9500:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9507:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b950d:	be bd 00 00 00       	mov    esi,0xbd
  5b9512:	48 89 c7             	mov    rdi,rax
  5b9515:	e8 20 b3 f1 ff       	call   4d483a
  5b951a:	85 c0                	test   eax,eax
  5b951c:	0f 94 c0             	sete   al
  5b951f:	84 c0                	test   al,al
  5b9521:	0f 84 1c 01 00 00    	je     5b9643
  5b9527:	c6 45 cb 01          	mov    BYTE PTR [rbp-0x35],0x1
  5b952b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9532:	66 c7 80 b8 18 00 00 	mov    WORD PTR [rax+0x18b8],0x0
  5b9539:	00 00 
  5b953b:	83 bd 74 ff ff ff 1e 	cmp    DWORD PTR [rbp-0x8c],0x1e
  5b9542:	0f 87 d8 00 00 00    	ja     5b9620
  5b9548:	8b 85 74 ff ff ff    	mov    eax,DWORD PTR [rbp-0x8c]
  5b954e:	48 98                	cdqe
  5b9550:	ba 01 00 00 00       	mov    edx,0x1
  5b9555:	48 89 d3             	mov    rbx,rdx
  5b9558:	89 c1                	mov    ecx,eax
  5b955a:	48 d3 e3             	shl    rbx,cl
  5b955d:	48 89 d8             	mov    rax,rbx
  5b9560:	48 89 c2             	mov    rdx,rax
  5b9563:	81 e2 06 83 1d 70    	and    edx,0x701d8306
  5b9569:	48 85 d2             	test   rdx,rdx
  5b956c:	75 0f                	jne    5b957d
  5b956e:	25 00 04 80 00       	and    eax,0x800400
  5b9573:	48 85 c0             	test   rax,rax
  5b9576:	75 6a                	jne    5b95e2
  5b9578:	e9 a3 00 00 00       	jmp    5b9620
  5b957d:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b9584:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9587:	48 83 c0 18          	add    rax,0x18
  5b958b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b958e:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b9594:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  5b959b:	be 41 00 00 00       	mov    esi,0x41
  5b95a0:	48 89 cf             	mov    rdi,rcx
  5b95a3:	ff d0                	call   rax
  5b95a5:	89 c1                	mov    ecx,eax
  5b95a7:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b95ae:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5b95b1:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b95b7:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b95be:	41 89 c8             	mov    r8d,ecx
  5b95c1:	b9 00 00 00 00       	mov    ecx,0x0
  5b95c6:	89 de                	mov    esi,ebx
  5b95c8:	48 89 c7             	mov    rdi,rax
  5b95cb:	e8 6c 12 0f 00       	call   6aa83c
  5b95d0:	89 c2                	mov    edx,eax
  5b95d2:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b95d9:	66 89 90 b6 18 00 00 	mov    WORD PTR [rax+0x18b6],dx
  5b95e0:	eb 42                	jmp    5b9624
  5b95e2:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b95e9:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5b95ec:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b95f2:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b95f9:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b95ff:	b9 00 00 00 00       	mov    ecx,0x0
  5b9604:	89 de                	mov    esi,ebx
  5b9606:	48 89 c7             	mov    rdi,rax
  5b9609:	e8 2e 12 0f 00       	call   6aa83c
  5b960e:	89 c2                	mov    edx,eax
  5b9610:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9617:	66 89 90 b6 18 00 00 	mov    WORD PTR [rax+0x18b6],dx
  5b961e:	eb 04                	jmp    5b9624
  5b9620:	c6 45 cb 00          	mov    BYTE PTR [rbp-0x35],0x0
  5b9624:	80 7d cb 00          	cmp    BYTE PTR [rbp-0x35],0x0
  5b9628:	74 19                	je     5b9643
  5b962a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9631:	ba 01 00 00 00       	mov    edx,0x1
  5b9636:	be 00 10 00 00       	mov    esi,0x1000
  5b963b:	48 89 c7             	mov    rdi,rax
  5b963e:	e8 55 fd fe ff       	call   5a9398
  5b9643:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b964a:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9651:	98                   	cwde
  5b9652:	89 c6                	mov    esi,eax
  5b9654:	48 8b 05 c5 42 8d 01 	mov    rax,QWORD PTR [rip+0x18d42c5]        # 1e8d920
  5b965b:	48 89 c7             	mov    rdi,rax
  5b965e:	e8 4b dc 01 00       	call   5d72ae
  5b9663:	85 c0                	test   eax,eax
  5b9665:	0f 95 c0             	setne  al
  5b9668:	84 c0                	test   al,al
  5b966a:	74 4f                	je     5b96bb
  5b966c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9673:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9679:	be 9f 00 00 00       	mov    esi,0x9f
  5b967e:	48 89 c7             	mov    rdi,rax
  5b9681:	e8 b4 b1 f1 ff       	call   4d483a
  5b9686:	89 c2                	mov    edx,eax
  5b9688:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b968f:	89 d6                	mov    esi,edx
  5b9691:	48 89 c7             	mov    rdi,rax
  5b9694:	e8 b1 df 01 00       	call   5d764a
  5b9699:	84 c0                	test   al,al
  5b969b:	74 10                	je     5b96ad
  5b969d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b96a4:	c6 80 a0 13 00 00 01 	mov    BYTE PTR [rax+0x13a0],0x1
  5b96ab:	eb 0e                	jmp    5b96bb
  5b96ad:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b96b4:	c6 80 a0 13 00 00 00 	mov    BYTE PTR [rax+0x13a0],0x0
  5b96bb:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b96c2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b96c5:	48 83 c0 20          	add    rax,0x20
  5b96c9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b96cc:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b96d3:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b96d9:	48 8b 9d 48 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xb8]
  5b96e0:	be 10 00 00 00       	mov    esi,0x10
  5b96e5:	48 89 df             	mov    rdi,rbx
  5b96e8:	ff d0                	call   rax
  5b96ea:	89 85 78 ff ff ff    	mov    DWORD PTR [rbp-0x88],eax
  5b96f0:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b96f7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b96fa:	48 83 c0 18          	add    rax,0x18
  5b96fe:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9701:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b9707:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  5b970e:	be 11 00 00 00       	mov    esi,0x11
  5b9713:	48 89 cf             	mov    rdi,rcx
  5b9716:	ff d0                	call   rax
  5b9718:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  5b971e:	83 bd 74 ff ff ff 14 	cmp    DWORD PTR [rbp-0x8c],0x14
  5b9725:	75 2d                	jne    5b9754
  5b9727:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b972e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9731:	48 83 c0 10          	add    rax,0x10
  5b9735:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9738:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  5b973f:	be 12 00 00 00       	mov    esi,0x12
  5b9744:	48 89 d7             	mov    rdi,rdx
  5b9747:	ff d0                	call   rax
  5b9749:	85 c0                	test   eax,eax
  5b974b:	7e 07                	jle    5b9754
  5b974d:	b8 01 00 00 00       	mov    eax,0x1
  5b9752:	eb 05                	jmp    5b9759
  5b9754:	b8 00 00 00 00       	mov    eax,0x0
  5b9759:	84 c0                	test   al,al
  5b975b:	74 27                	je     5b9784
  5b975d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9764:	c7 80 98 13 00 00 64 	mov    DWORD PTR [rax+0x1398],0x64
  5b976b:	00 00 00 
  5b976e:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9775:	c7 80 9c 13 00 00 64 	mov    DWORD PTR [rax+0x139c],0x64
  5b977c:	00 00 00 
  5b977f:	e9 d4 00 00 00       	jmp    5b9858
  5b9784:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b978b:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5b978e:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b9794:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b979b:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b97a1:	b9 00 00 00 00       	mov    ecx,0x0
  5b97a6:	89 de                	mov    esi,ebx
  5b97a8:	48 89 c7             	mov    rdi,rax
  5b97ab:	e8 8c 10 0f 00       	call   6aa83c
  5b97b0:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5b97b3:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b97ba:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5b97bd:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b97c3:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b97ca:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b97d0:	b9 01 00 00 00       	mov    ecx,0x1
  5b97d5:	89 de                	mov    esi,ebx
  5b97d7:	48 89 c7             	mov    rdi,rax
  5b97da:	e8 5d 10 0f 00       	call   6aa83c
  5b97df:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5b97e2:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  5b97e6:	7e 23                	jle    5b980b
  5b97e8:	f3 0f 2a 85 78 ff ff 	cvtsi2ss xmm0,DWORD PTR [rbp-0x88]
  5b97ef:	ff 
  5b97f0:	f3 0f 2a 4d cc       	cvtsi2ss xmm1,DWORD PTR [rbp-0x34]
  5b97f5:	f3 0f 5e c1          	divss  xmm0,xmm1
  5b97f9:	f3 0f 10 0d a7 a1 dd 	movss  xmm1,DWORD PTR [rip+0xdda1a7]        # 13939a8
  5b9800:	00 
  5b9801:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5b9805:	f3 0f 2c c0          	cvttss2si eax,xmm0
  5b9809:	eb 05                	jmp    5b9810
  5b980b:	b8 00 00 00 00       	mov    eax,0x0
  5b9810:	48 8b 95 18 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe8]
  5b9817:	89 82 98 13 00 00    	mov    DWORD PTR [rdx+0x1398],eax
  5b981d:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  5b9821:	7e 23                	jle    5b9846
  5b9823:	f3 0f 2a 85 7c ff ff 	cvtsi2ss xmm0,DWORD PTR [rbp-0x84]
  5b982a:	ff 
  5b982b:	f3 0f 2a 4d d0       	cvtsi2ss xmm1,DWORD PTR [rbp-0x30]
  5b9830:	f3 0f 5e c1          	divss  xmm0,xmm1
  5b9834:	f3 0f 10 0d 6c a1 dd 	movss  xmm1,DWORD PTR [rip+0xdda16c]        # 13939a8
  5b983b:	00 
  5b983c:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5b9840:	f3 0f 2c c0          	cvttss2si eax,xmm0
  5b9844:	eb 05                	jmp    5b984b
  5b9846:	b8 00 00 00 00       	mov    eax,0x0
  5b984b:	48 8b 95 18 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe8]
  5b9852:	89 82 9c 13 00 00    	mov    DWORD PTR [rdx+0x139c],eax
  5b9858:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b985f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9862:	48 83 c0 10          	add    rax,0x10
  5b9866:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9869:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  5b9870:	be 04 00 00 00       	mov    esi,0x4
  5b9875:	48 89 d7             	mov    rdi,rdx
  5b9878:	ff d0                	call   rax
  5b987a:	83 f8 0a             	cmp    eax,0xa
  5b987d:	0f 94 c0             	sete   al
  5b9880:	84 c0                	test   al,al
  5b9882:	74 2f                	je     5b98b3
  5b9884:	8b 85 3c ff ff ff    	mov    eax,DWORD PTR [rbp-0xc4]
  5b988a:	0f b6 d0             	movzx  edx,al
  5b988d:	8b 85 38 ff ff ff    	mov    eax,DWORD PTR [rbp-0xc8]
  5b9893:	98                   	cwde
  5b9894:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b989b:	48 8d 99 d8 14 00 00 	lea    rbx,[rcx+0x14d8]
  5b98a2:	89 d1                	mov    ecx,edx
  5b98a4:	89 c2                	mov    edx,eax
  5b98a6:	be 03 00 00 00       	mov    esi,0x3
  5b98ab:	48 89 df             	mov    rdi,rbx
  5b98ae:	e8 61 a3 0f 00       	call   6b3c14
  5b98b3:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b98ba:	8b 80 98 13 00 00    	mov    eax,DWORD PTR [rax+0x1398]
  5b98c0:	85 c0                	test   eax,eax
  5b98c2:	7e 2b                	jle    5b98ef
  5b98c4:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  5b98ca:	6b c0 64             	imul   eax,eax,0x64
  5b98cd:	48 8b 95 18 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe8]
  5b98d4:	8b 92 98 13 00 00    	mov    edx,DWORD PTR [rdx+0x1398]
  5b98da:	89 95 0c ff ff ff    	mov    DWORD PTR [rbp-0xf4],edx
  5b98e0:	89 c2                	mov    edx,eax
  5b98e2:	c1 fa 1f             	sar    edx,0x1f
  5b98e5:	f7 bd 0c ff ff ff    	idiv   DWORD PTR [rbp-0xf4]
  5b98eb:	89 c1                	mov    ecx,eax
  5b98ed:	eb 05                	jmp    5b98f4
  5b98ef:	b9 00 00 00 00       	mov    ecx,0x0
  5b98f4:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b98fb:	8b 80 9c 13 00 00    	mov    eax,DWORD PTR [rax+0x139c]
  5b9901:	85 c0                	test   eax,eax
  5b9903:	7e 29                	jle    5b992e
  5b9905:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  5b990b:	6b c0 64             	imul   eax,eax,0x64
  5b990e:	48 8b 95 18 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe8]
  5b9915:	8b 92 9c 13 00 00    	mov    edx,DWORD PTR [rdx+0x139c]
  5b991b:	89 95 0c ff ff ff    	mov    DWORD PTR [rbp-0xf4],edx
  5b9921:	89 c2                	mov    edx,eax
  5b9923:	c1 fa 1f             	sar    edx,0x1f
  5b9926:	f7 bd 0c ff ff ff    	idiv   DWORD PTR [rbp-0xf4]
  5b992c:	eb 05                	jmp    5b9933
  5b992e:	b8 00 00 00 00       	mov    eax,0x0
  5b9933:	8d 14 01             	lea    edx,[rcx+rax*1]
  5b9936:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b993d:	89 90 ac 18 00 00    	mov    DWORD PTR [rax+0x18ac],edx
  5b9943:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b994a:	c7 80 b0 18 00 00 00 	mov    DWORD PTR [rax+0x18b0],0x0
  5b9951:	00 00 00 
  5b9954:	83 bd 74 ff ff ff 0d 	cmp    DWORD PTR [rbp-0x8c],0xd
  5b995b:	0f 84 ae 00 00 00    	je     5b9a0f
  5b9961:	83 bd 74 ff ff ff 11 	cmp    DWORD PTR [rbp-0x8c],0x11
  5b9968:	74 09                	je     5b9973
  5b996a:	83 bd 74 ff ff ff 14 	cmp    DWORD PTR [rbp-0x8c],0x14
  5b9971:	75 4b                	jne    5b99be
  5b9973:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b997a:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b9981:	0f be d0             	movsx  edx,al
  5b9984:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b998b:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9992:	98                   	cwde
  5b9993:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b999a:	48 8d 99 d8 14 00 00 	lea    rbx,[rcx+0x14d8]
  5b99a1:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b99a7:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b99ad:	b9 00 00 00 00       	mov    ecx,0x0
  5b99b2:	89 c6                	mov    esi,eax
  5b99b4:	48 89 df             	mov    rdi,rbx
  5b99b7:	e8 62 a8 0f 00       	call   6b421e
  5b99bc:	eb 51                	jmp    5b9a0f
  5b99be:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b99c5:	8b 88 ac 18 00 00    	mov    ecx,DWORD PTR [rax+0x18ac]
  5b99cb:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b99d2:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b99d9:	0f be d0             	movsx  edx,al
  5b99dc:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b99e3:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b99ea:	98                   	cwde
  5b99eb:	48 8b 9d 18 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xe8]
  5b99f2:	48 81 c3 d8 14 00 00 	add    rbx,0x14d8
  5b99f9:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b99ff:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b9a05:	89 c6                	mov    esi,eax
  5b9a07:	48 89 df             	mov    rdi,rbx
  5b9a0a:	e8 0f a8 0f 00       	call   6b421e
  5b9a0f:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9a16:	48 8d 95 30 ff ff ff 	lea    rdx,[rbp-0xd0]
  5b9a1d:	48 8d 8d 34 ff ff ff 	lea    rcx,[rbp-0xcc]
  5b9a24:	48 89 ce             	mov    rsi,rcx
  5b9a27:	48 89 c7             	mov    rdi,rax
  5b9a2a:	e8 5b 62 04 00       	call   5ffc8a
  5b9a2f:	c7 85 2c ff ff ff 00 	mov    DWORD PTR [rbp-0xd4],0x0
  5b9a36:	00 00 00 
  5b9a39:	c7 85 28 ff ff ff 00 	mov    DWORD PTR [rbp-0xd8],0x0
  5b9a40:	00 00 00 
  5b9a43:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9a4a:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5b9a50:	83 f8 ff             	cmp    eax,0xffffffff
  5b9a53:	75 39                	jne    5b9a8e
  5b9a55:	48 83 bd 58 ff ff ff 	cmp    QWORD PTR [rbp-0xa8],0x0
  5b9a5c:	00 
  5b9a5d:	74 25                	je     5b9a84
  5b9a5f:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b9a66:	48 8d 95 28 ff ff ff 	lea    rdx,[rbp-0xd8]
  5b9a6d:	48 8d 8d 2c ff ff ff 	lea    rcx,[rbp-0xd4]
  5b9a74:	48 89 ce             	mov    rsi,rcx
  5b9a77:	48 89 c7             	mov    rdi,rax
  5b9a7a:	e8 0b 62 04 00       	call   5ffc8a
  5b9a7f:	e9 f2 00 00 00       	jmp    5b9b76
  5b9a84:	b8 00 00 00 00       	mov    eax,0x0
  5b9a89:	e9 20 05 00 00       	jmp    5b9fae
  5b9a8e:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9a95:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5b9a9b:	83 f8 fe             	cmp    eax,0xfffffffe
  5b9a9e:	0f 85 ac 00 00 00    	jne    5b9b50
  5b9aa4:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9aab:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5b9ab1:	89 c6                	mov    esi,eax
  5b9ab3:	48 8b 05 46 45 8d 01 	mov    rax,QWORD PTR [rip+0x18d4546]        # 1e8e000
  5b9aba:	48 89 c7             	mov    rdi,rax
  5b9abd:	e8 e6 dd 01 00       	call   5d78a8
  5b9ac2:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5b9ac5:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  5b9acc:	00 
  5b9acd:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  5b9ad1:	7e 4b                	jle    5b9b1e
  5b9ad3:	48 8b 05 76 17 8d 01 	mov    rax,QWORD PTR [rip+0x18d1776]        # 1e8b250
  5b9ada:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  5b9add:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5b9ae0:	7e 3c                	jle    5b9b1e
  5b9ae2:	48 8b 05 17 45 8d 01 	mov    rax,QWORD PTR [rip+0x18d4517]        # 1e8e000
  5b9ae9:	48 89 c7             	mov    rdi,rax
  5b9aec:	e8 e1 dd 01 00       	call   5d78d2
  5b9af1:	48 89 c1             	mov    rcx,rax
  5b9af4:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5b9af7:	48 63 d0             	movsxd rdx,eax
  5b9afa:	48 89 d0             	mov    rax,rdx
  5b9afd:	48 c1 e0 03          	shl    rax,0x3
  5b9b01:	48 01 d0             	add    rax,rdx
  5b9b04:	48 c1 e0 05          	shl    rax,0x5
  5b9b08:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5b9b0c:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5b9b10:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  5b9b15:	74 07                	je     5b9b1e
  5b9b17:	b8 01 00 00 00       	mov    eax,0x1
  5b9b1c:	eb 05                	jmp    5b9b23
  5b9b1e:	b8 00 00 00 00       	mov    eax,0x0
  5b9b23:	84 c0                	test   al,al
  5b9b25:	74 1f                	je     5b9b46
  5b9b27:	48 8d 95 28 ff ff ff 	lea    rdx,[rbp-0xd8]
  5b9b2e:	48 8d 8d 2c ff ff ff 	lea    rcx,[rbp-0xd4]
  5b9b35:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b9b39:	48 89 ce             	mov    rsi,rcx
  5b9b3c:	48 89 c7             	mov    rdi,rax
  5b9b3f:	e8 70 df 01 00       	call   5d7ab4
  5b9b44:	eb 30                	jmp    5b9b76
  5b9b46:	b8 00 00 00 00       	mov    eax,0x0
  5b9b4b:	e9 5e 04 00 00       	jmp    5b9fae
  5b9b50:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9b57:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5b9b5d:	89 85 2c ff ff ff    	mov    DWORD PTR [rbp-0xd4],eax
  5b9b63:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9b6a:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5b9b70:	89 85 28 ff ff ff    	mov    DWORD PTR [rbp-0xd8],eax
  5b9b76:	8b 95 34 ff ff ff    	mov    edx,DWORD PTR [rbp-0xcc]
  5b9b7c:	8b 85 2c ff ff ff    	mov    eax,DWORD PTR [rbp-0xd4]
  5b9b82:	39 c2                	cmp    edx,eax
  5b9b84:	75 10                	jne    5b9b96
  5b9b86:	8b 95 30 ff ff ff    	mov    edx,DWORD PTR [rbp-0xd0]
  5b9b8c:	8b 85 28 ff ff ff    	mov    eax,DWORD PTR [rbp-0xd8]
  5b9b92:	39 c2                	cmp    edx,eax
  5b9b94:	74 4a                	je     5b9be0
  5b9b96:	8b 8d 28 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xd8]
  5b9b9c:	8b 95 2c ff ff ff    	mov    edx,DWORD PTR [rbp-0xd4]
  5b9ba2:	8b 9d 30 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xd0]
  5b9ba8:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  5b9bae:	89 de                	mov    esi,ebx
  5b9bb0:	89 c7                	mov    edi,eax
  5b9bb2:	e8 ca d1 f5 ff       	call   516d81
  5b9bb7:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5b9bba:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5b9bbd:	be 40 00 00 00       	mov    esi,0x40
  5b9bc2:	89 c7                	mov    edi,eax
  5b9bc4:	e8 12 d3 f5 ff       	call   516edb
  5b9bc9:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5b9bcc:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9bd3:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5b9bd6:	89 d6                	mov    esi,edx
  5b9bd8:	48 89 c7             	mov    rdi,rax
  5b9bdb:	e8 ce 69 04 00       	call   6005ae
  5b9be0:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9be7:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5b9bee:	66 85 c0             	test   ax,ax
  5b9bf1:	0f 84 0e 01 00 00    	je     5b9d05
  5b9bf7:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9bfe:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5b9c05:	98                   	cwde
  5b9c06:	48 8b 95 18 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe8]
  5b9c0d:	48 8d 9a d8 14 00 00 	lea    rbx,[rdx+0x14d8]
  5b9c14:	b9 00 00 00 00       	mov    ecx,0x0
  5b9c19:	ba 00 00 00 00       	mov    edx,0x0
  5b9c1e:	89 c6                	mov    esi,eax
  5b9c20:	48 89 df             	mov    rdi,rbx
  5b9c23:	e8 48 a2 0f 00       	call   6b3e70
  5b9c28:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  5b9c2f:	00 
  5b9c30:	75 11                	jne    5b9c43
  5b9c32:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9c39:	48 89 c7             	mov    rdi,rax
  5b9c3c:	e8 bb 4a 01 00       	call   5ce6fc
  5b9c41:	eb 07                	jmp    5b9c4a
  5b9c43:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b9c4a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5b9c4e:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5b9c53:	0f 84 ac 00 00 00    	je     5b9d05
  5b9c59:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9c60:	0f b6 80 96 13 00 00 	movzx  eax,BYTE PTR [rax+0x1396]
  5b9c67:	0f b6 d0             	movzx  edx,al
  5b9c6a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9c71:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5b9c78:	0f bf d8             	movsx  ebx,ax
  5b9c7b:	48 8b b5 58 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xa8]
  5b9c82:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b9c89:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5b9c8d:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b9c94:	ff 
  5b9c95:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5b9c9c:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b9ca2:	49 89 f0             	mov    r8,rsi
  5b9ca5:	89 de                	mov    esi,ebx
  5b9ca7:	48 89 c7             	mov    rdi,rax
  5b9caa:	e8 03 67 f2 ff       	call   4e03b2
  5b9caf:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9cb6:	0f b6 80 96 13 00 00 	movzx  eax,BYTE PTR [rax+0x1396]
  5b9cbd:	0f b6 d0             	movzx  edx,al
  5b9cc0:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9cc7:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5b9cce:	0f bf d8             	movsx  ebx,ax
  5b9cd1:	48 8b b5 58 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xa8]
  5b9cd8:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b9cdf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5b9ce3:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b9cea:	ff 
  5b9ceb:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5b9cf2:	41 b9 0b 00 00 00    	mov    r9d,0xb
  5b9cf8:	49 89 f0             	mov    r8,rsi
  5b9cfb:	89 de                	mov    esi,ebx
  5b9cfd:	48 89 c7             	mov    rdi,rax
  5b9d00:	e8 ad 66 f2 ff       	call   4e03b2
  5b9d05:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  5b9d0c:	00 
  5b9d0d:	75 11                	jne    5b9d20
  5b9d0f:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9d16:	48 89 c7             	mov    rdi,rax
  5b9d19:	e8 de 49 01 00       	call   5ce6fc
  5b9d1e:	eb 07                	jmp    5b9d27
  5b9d20:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b9d27:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5b9d2b:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5b9d30:	0f 84 ac 00 00 00    	je     5b9de2
  5b9d36:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9d3d:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b9d44:	0f be d0             	movsx  edx,al
  5b9d47:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9d4e:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9d55:	0f bf d8             	movsx  ebx,ax
  5b9d58:	48 8b b5 58 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xa8]
  5b9d5f:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b9d66:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b9d6a:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b9d71:	ff 
  5b9d72:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5b9d79:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b9d7f:	49 89 f0             	mov    r8,rsi
  5b9d82:	89 de                	mov    esi,ebx
  5b9d84:	48 89 c7             	mov    rdi,rax
  5b9d87:	e8 26 66 f2 ff       	call   4e03b2
  5b9d8c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9d93:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b9d9a:	0f be d0             	movsx  edx,al
  5b9d9d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9da4:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9dab:	0f bf d8             	movsx  ebx,ax
  5b9dae:	48 8b b5 58 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xa8]
  5b9db5:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b9dbc:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b9dc0:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b9dc7:	ff 
  5b9dc8:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5b9dcf:	41 b9 0b 00 00 00    	mov    r9d,0xb
  5b9dd5:	49 89 f0             	mov    r8,rsi
  5b9dd8:	89 de                	mov    esi,ebx
  5b9dda:	48 89 c7             	mov    rdi,rax
  5b9ddd:	e8 d0 65 f2 ff       	call   4e03b2
  5b9de2:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b9de9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9dec:	48 83 c0 10          	add    rax,0x10
  5b9df0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9df3:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  5b9dfa:	be 06 00 00 00       	mov    esi,0x6
  5b9dff:	48 89 d7             	mov    rdi,rdx
  5b9e02:	ff d0                	call   rax
  5b9e04:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  5b9e07:	83 7d 8c 03          	cmp    DWORD PTR [rbp-0x74],0x3
  5b9e0b:	0f 84 98 00 00 00    	je     5b9ea9
  5b9e11:	83 7d 8c 07          	cmp    DWORD PTR [rbp-0x74],0x7
  5b9e15:	0f 84 8e 00 00 00    	je     5b9ea9
  5b9e1b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9e22:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9e28:	be 08 01 00 00       	mov    esi,0x108
  5b9e2d:	48 89 c7             	mov    rdi,rax
  5b9e30:	e8 05 aa f1 ff       	call   4d483a
  5b9e35:	85 c0                	test   eax,eax
  5b9e37:	0f 9f c0             	setg   al
  5b9e3a:	84 c0                	test   al,al
  5b9e3c:	74 26                	je     5b9e64
  5b9e3e:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9e45:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9e4b:	b9 01 00 00 00       	mov    ecx,0x1
  5b9e50:	ba ff ff ff ff       	mov    edx,0xffffffff
  5b9e55:	be 08 01 00 00       	mov    esi,0x108
  5b9e5a:	48 89 c7             	mov    rdi,rax
  5b9e5d:	e8 7e 0d 05 00       	call   60abe0
  5b9e62:	eb 61                	jmp    5b9ec5
  5b9e64:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9e6b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9e71:	be 07 01 00 00       	mov    esi,0x107
  5b9e76:	48 89 c7             	mov    rdi,rax
  5b9e79:	e8 bc a9 f1 ff       	call   4d483a
  5b9e7e:	89 c7                	mov    edi,eax
  5b9e80:	e8 7b ab f1 ff       	call   4d4a00
  5b9e85:	85 c0                	test   eax,eax
  5b9e87:	0f 94 c0             	sete   al
  5b9e8a:	84 c0                	test   al,al
  5b9e8c:	74 36                	je     5b9ec4
  5b9e8e:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9e95:	ba 00 00 00 00       	mov    edx,0x0
  5b9e9a:	be 00 00 00 00       	mov    esi,0x0
  5b9e9f:	48 89 c7             	mov    rdi,rax
  5b9ea2:	e8 25 90 00 00       	call   5c2ecc
  5b9ea7:	eb 1c                	jmp    5b9ec5
  5b9ea9:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9eb0:	ba 00 00 00 00       	mov    edx,0x0
  5b9eb5:	be 00 00 00 00       	mov    esi,0x0
  5b9eba:	48 89 c7             	mov    rdi,rax
  5b9ebd:	e8 0a 90 00 00       	call   5c2ecc
  5b9ec2:	eb 01                	jmp    5b9ec5
  5b9ec4:	90                   	nop
  5b9ec5:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  5b9ecc:	00 
  5b9ecd:	74 44                	je     5b9f13
  5b9ecf:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9ed6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9edc:	be c5 00 00 00       	mov    esi,0xc5
  5b9ee1:	48 89 c7             	mov    rdi,rax
  5b9ee4:	e8 51 a9 f1 ff       	call   4d483a
  5b9ee9:	89 c7                	mov    edi,eax
  5b9eeb:	e8 10 ab f1 ff       	call   4d4a00
  5b9ef0:	85 c0                	test   eax,eax
  5b9ef2:	0f 94 c0             	sete   al
  5b9ef5:	84 c0                	test   al,al
  5b9ef7:	74 1a                	je     5b9f13
  5b9ef9:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b9f00:	48 05 a8 03 00 00    	add    rax,0x3a8
  5b9f06:	be 00 00 00 00       	mov    esi,0x0
  5b9f0b:	48 89 c7             	mov    rdi,rax
  5b9f0e:	e8 53 e7 1a 00       	call   768666
  5b9f13:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9f1a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9f20:	be 00 02 00 00       	mov    esi,0x200
  5b9f25:	48 89 c7             	mov    rdi,rax
  5b9f28:	e8 a7 5b 05 00       	call   60fad4
  5b9f2d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9f34:	ba 01 00 00 00       	mov    edx,0x1
  5b9f39:	be 00 04 00 00       	mov    esi,0x400
  5b9f3e:	48 89 c7             	mov    rdi,rax
  5b9f41:	e8 52 f4 fe ff       	call   5a9398
  5b9f46:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9f4d:	be 07 00 00 00       	mov    esi,0x7
  5b9f52:	48 89 c7             	mov    rdi,rax
  5b9f55:	e8 6c 0f ff ff       	call   5aaec6
  5b9f5a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9f61:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b9f68:	0f be c8             	movsx  ecx,al
  5b9f6b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9f72:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9f79:	0f bf d0             	movsx  edx,ax
  5b9f7c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9f83:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b9f89:	f3 0f 10 05 13 9a dd 	movss  xmm0,DWORD PTR [rip+0xdd9a13]        # 13939a4
  5b9f90:	00 
  5b9f91:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b9f97:	48 89 c6             	mov    rsi,rax
  5b9f9a:	48 8b 05 7f 39 8d 01 	mov    rax,QWORD PTR [rip+0x18d397f]        # 1e8d920
  5b9fa1:	48 89 c7             	mov    rdi,rax
  5b9fa4:	e8 a1 72 10 00       	call   6c124a
  5b9fa9:	b8 01 00 00 00       	mov    eax,0x1
  5b9fae:	48 81 c4 08 01 00 00 	add    rsp,0x108
  5b9fb5:	5b                   	pop    rbx
  5b9fb6:	c9                   	leave
  5b9fb7:	c3                   	ret
