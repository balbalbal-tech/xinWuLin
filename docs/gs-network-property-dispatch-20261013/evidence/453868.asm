
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000453868 <_ZN6KMutexD1Ev@@Base-0x7ea4>:
  453868:	55                   	push   rbp
  453869:	48 89 e5             	mov    rbp,rsp
  45386c:	41 56                	push   r14
  45386e:	41 55                	push   r13
  453870:	41 54                	push   r12
  453872:	53                   	push   rbx
  453873:	48 81 ec 00 01 00 00 	sub    rsp,0x100
  45387a:	48 89 bd 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rdi
  453881:	bf c0 b8 f5 01       	mov    edi,0x1f5b8c0
  453886:	e8 9b 7e 00 00       	call   45b726 <_ZN6KMutexD1Ev@@Base+0x1a>
  45388b:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  45388f:	b8 00 00 00 00       	mov    eax,0x0
  453894:	b9 05 00 00 00       	mov    ecx,0x5
  453899:	48 89 d7             	mov    rdi,rdx
  45389c:	f3 48 ab             	rep stos QWORD PTR es:[rdi],rax
  45389f:	48 89 fa             	mov    rdx,rdi
  4538a2:	89 02                	mov    DWORD PTR [rdx],eax
  4538a4:	48 83 c2 04          	add    rdx,0x4
  4538a8:	e8 2b 75 ff ff       	call   44add8 <clock@plt>
  4538ad:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  4538b0:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  4538b7:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  4538be:	48 8d 55 b4          	lea    rdx,[rbp-0x4c]
  4538c2:	48 89 d6             	mov    rsi,rdx
  4538c5:	48 89 c7             	mov    rdi,rax
  4538c8:	e8 75 7b 22 00       	call   67b442 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x290>
  4538cd:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  4538d4:	89 42 10             	mov    DWORD PTR [rdx+0x10],eax
  4538d7:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4538da:	85 c0                	test   eax,eax
  4538dc:	74 14                	je     4538f2 <_ZNSaIcED1Ev@plt+0x761a>
  4538de:	bf c0 b8 f5 01       	mov    edi,0x1f5b8c0
  4538e3:	e8 66 7e 00 00       	call   45b74e <_ZN6KMutexD1Ev@@Base+0x42>
  4538e8:	b8 00 00 00 00       	mov    eax,0x0
  4538ed:	e9 26 06 00 00       	jmp    453f18 <_ZNSaIcED1Ev@plt+0x7c40>
  4538f2:	e8 e1 74 ff ff       	call   44add8 <clock@plt>
  4538f7:	2b 45 b8             	sub    eax,DWORD PTR [rbp-0x48]
  4538fa:	89 45 84             	mov    DWORD PTR [rbp-0x7c],eax
  4538fd:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  453904:	48 89 c7             	mov    rdi,rax
  453907:	e8 3e 08 00 00       	call   45414a <_ZNSaIcED1Ev@plt+0x7e72>
  45390c:	e8 c7 74 ff ff       	call   44add8 <clock@plt>
  453911:	2b 45 b8             	sub    eax,DWORD PTR [rbp-0x48]
  453914:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  453917:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  45391e:	48 89 c7             	mov    rdi,rax
  453921:	e8 7e 0f 00 00       	call   4548a4 <_ZNSaIcED1Ev@plt+0x85cc>
  453926:	e8 ad 74 ff ff       	call   44add8 <clock@plt>
  45392b:	2b 45 b8             	sub    eax,DWORD PTR [rbp-0x48]
  45392e:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  453931:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  453938:	48 89 c7             	mov    rdi,rax
  45393b:	e8 e8 0a 00 00       	call   454428 <_ZNSaIcED1Ev@plt+0x8150>
  453940:	e8 93 74 ff ff       	call   44add8 <clock@plt>
  453945:	2b 45 b8             	sub    eax,DWORD PTR [rbp-0x48]
  453948:	89 45 90             	mov    DWORD PTR [rbp-0x70],eax
  45394b:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  453952:	48 89 c7             	mov    rdi,rax
  453955:	e8 0c 0d 00 00       	call   454666 <_ZNSaIcED1Ev@plt+0x838e>
  45395a:	e8 79 74 ff ff       	call   44add8 <clock@plt>
  45395f:	2b 45 b8             	sub    eax,DWORD PTR [rbp-0x48]
  453962:	89 45 94             	mov    DWORD PTR [rbp-0x6c],eax
  453965:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  45396c:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  45396f:	89 c6                	mov    esi,eax
  453971:	bf 20 61 f6 01       	mov    edi,0x1f66120
  453976:	e8 f3 b4 03 00       	call   48ee6e <_ZN6KMutexD1Ev@@Base+0x33762>
  45397b:	e8 58 74 ff ff       	call   44add8 <clock@plt>
  453980:	2b 45 b8             	sub    eax,DWORD PTR [rbp-0x48]
  453983:	89 45 98             	mov    DWORD PTR [rbp-0x68],eax
  453986:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  45398d:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  453990:	89 c6                	mov    esi,eax
  453992:	bf 80 4f f6 01       	mov    edi,0x1f64f80
  453997:	e8 24 bb 02 00       	call   47f4c0 <_ZN6KMutexD1Ev@@Base+0x23db4>
  45399c:	e8 37 74 ff ff       	call   44add8 <clock@plt>
  4539a1:	2b 45 b8             	sub    eax,DWORD PTR [rbp-0x48]
  4539a4:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  4539a7:	bf 20 de f5 01       	mov    edi,0x1f5de20
  4539ac:	e8 c5 7d 00 00       	call   45b776 <_ZN6KMutexD1Ev@@Base+0x6a>
  4539b1:	48 85 c0             	test   rax,rax
  4539b4:	0f 95 c0             	setne  al
  4539b7:	84 c0                	test   al,al
  4539b9:	0f 84 c7 00 00 00    	je     453a86 <_ZNSaIcED1Ev@plt+0x77ae>
  4539bf:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  4539c6:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
  4539c9:	ba 39 8e e3 38       	mov    edx,0x38e38e39
  4539ce:	89 c8                	mov    eax,ecx
  4539d0:	f7 ea                	imul   edx
  4539d2:	c1 fa 02             	sar    edx,0x2
  4539d5:	89 c8                	mov    eax,ecx
  4539d7:	c1 f8 1f             	sar    eax,0x1f
  4539da:	29 c2                	sub    edx,eax
  4539dc:	89 d0                	mov    eax,edx
  4539de:	c1 e0 03             	shl    eax,0x3
  4539e1:	01 d0                	add    eax,edx
  4539e3:	01 c0                	add    eax,eax
  4539e5:	89 ca                	mov    edx,ecx
  4539e7:	29 c2                	sub    edx,eax
  4539e9:	69 c2 b4 00 00 00    	imul   eax,edx,0xb4
  4539ef:	85 c0                	test   eax,eax
  4539f1:	0f 85 8f 00 00 00    	jne    453a86 <_ZNSaIcED1Ev@plt+0x77ae>
  4539f7:	8b 05 63 90 b0 01    	mov    eax,DWORD PTR [rip+0x1b09063]        # 1f5ca60 <_ZTVN10__cxxabiv120__si_class_type_infoE@CXXABI_1.3+0x1a40>
  4539fd:	85 c0                	test   eax,eax
  4539ff:	75 25                	jne    453a26 <_ZNSaIcED1Ev@plt+0x774e>
  453a01:	ba 60 ca f5 01       	mov    edx,0x1f5ca60
  453a06:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  453a0d:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  453a14:	b9 00 00 00 00       	mov    ecx,0x0
  453a19:	be 14 00 00 00       	mov    esi,0x14
  453a1e:	48 89 c7             	mov    rdi,rax
  453a21:	e8 f0 2f 22 00       	call   676a16 <_ZN16iCoreServerShellD1Ev@@Base+0x2cf6>
  453a26:	c6 85 30 ff ff ff 00 	mov    BYTE PTR [rbp-0xd0],0x0
  453a2d:	c6 85 31 ff ff ff 31 	mov    BYTE PTR [rbp-0xcf],0x31
  453a34:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  453a3b:	48 83 c0 02          	add    rax,0x2
  453a3f:	ba 40 00 00 00       	mov    edx,0x40
  453a44:	be 60 ca f5 01       	mov    esi,0x1f5ca60
  453a49:	48 89 c7             	mov    rdi,rax
  453a4c:	e8 77 85 ff ff       	call   44bfc8 <memcpy@plt>
  453a51:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  453a58:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  453a5f:	48 89 c7             	mov    rdi,rax
  453a62:	e8 f9 03 22 00       	call   673e60 <_ZN16iCoreServerShellD1Ev@@Base+0x140>
  453a67:	89 85 72 ff ff ff    	mov    DWORD PTR [rbp-0x8e],eax
  453a6d:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  453a74:	ba 46 00 00 00       	mov    edx,0x46
  453a79:	48 89 c6             	mov    rsi,rax
  453a7c:	bf 20 de f5 01       	mov    edi,0x1f5de20
  453a81:	e8 22 1c 04 00       	call   4956a8 <_ZN6KMutexD1Ev@@Base+0x39f9c>
  453a86:	e8 4d 73 ff ff       	call   44add8 <clock@plt>
  453a8b:	2b 45 b8             	sub    eax,DWORD PTR [rbp-0x48]
  453a8e:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  453a91:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  453a98:	48 89 c7             	mov    rdi,rax
  453a9b:	e8 88 04 00 00       	call   453f28 <_ZNSaIcED1Ev@plt+0x7c50>
  453aa0:	e8 33 73 ff ff       	call   44add8 <clock@plt>
  453aa5:	2b 45 b8             	sub    eax,DWORD PTR [rbp-0x48]
  453aa8:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  453aab:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  453ab2:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  453ab5:	83 e0 0f             	and    eax,0xf
  453ab8:	85 c0                	test   eax,eax
  453aba:	0f 94 c0             	sete   al
  453abd:	0f b6 c0             	movzx  eax,al
  453ac0:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  453ac3:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  453aca:	e9 29 03 00 00       	jmp    453df8 <_ZNSaIcED1Ev@plt+0x7b20>
  453acf:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453ad2:	89 c6                	mov    esi,eax
  453ad4:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453ad9:	e8 06 80 04 00       	call   49bae4 <_ZN6KMutexD1Ev@@Base+0x403d8>
  453ade:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  453ae1:	83 7d c8 00          	cmp    DWORD PTR [rbp-0x38],0x0
  453ae5:	0f 8e 90 01 00 00    	jle    453c7b <_ZNSaIcED1Ev@plt+0x79a3>
  453aeb:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453aee:	89 c6                	mov    esi,eax
  453af0:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453af5:	e8 ea 7f 04 00       	call   49bae4 <_ZN6KMutexD1Ev@@Base+0x403d8>
  453afa:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  453b01:	8b 52 10             	mov    edx,DWORD PTR [rdx+0x10]
  453b04:	39 d0                	cmp    eax,edx
  453b06:	0f 9c c0             	setl   al
  453b09:	84 c0                	test   al,al
  453b0b:	0f 84 6a 01 00 00    	je     453c7b <_ZNSaIcED1Ev@plt+0x79a3>
  453b11:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453b14:	89 c6                	mov    esi,eax
  453b16:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453b1b:	e8 7c 80 04 00       	call   49bb9c <_ZN6KMutexD1Ev@@Base+0x40490>
  453b20:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  453b23:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453b26:	89 c6                	mov    esi,eax
  453b28:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453b2d:	e8 98 80 04 00       	call   49bbca <_ZN6KMutexD1Ev@@Base+0x404be>
  453b32:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  453b35:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  453b39:	75 28                	jne    453b63 <_ZNSaIcED1Ev@plt+0x788b>
  453b3b:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453b3e:	89 c6                	mov    esi,eax
  453b40:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453b45:	e8 34 28 03 00       	call   48637e <_ZN6KMutexD1Ev@@Base+0x2ac72>
  453b4a:	48 89 c2             	mov    rdx,rax
  453b4d:	be 08 72 35 01       	mov    esi,0x1357208
  453b52:	bf 06 00 00 00       	mov    edi,0x6
  453b57:	b8 00 00 00 00       	mov    eax,0x0
  453b5c:	e8 3b c7 b0 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  453b61:	eb 54                	jmp    453bb7 <_ZNSaIcED1Ev@plt+0x78df>
  453b63:	83 7d cc 01          	cmp    DWORD PTR [rbp-0x34],0x1
  453b67:	75 28                	jne    453b91 <_ZNSaIcED1Ev@plt+0x78b9>
  453b69:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453b6c:	89 c6                	mov    esi,eax
  453b6e:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453b73:	e8 06 28 03 00       	call   48637e <_ZN6KMutexD1Ev@@Base+0x2ac72>
  453b78:	48 89 c2             	mov    rdx,rax
  453b7b:	be 40 72 35 01       	mov    esi,0x1357240
  453b80:	bf 06 00 00 00       	mov    edi,0x6
  453b85:	b8 00 00 00 00       	mov    eax,0x0
  453b8a:	e8 0d c7 b0 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  453b8f:	eb 26                	jmp    453bb7 <_ZNSaIcED1Ev@plt+0x78df>
  453b91:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453b94:	89 c6                	mov    esi,eax
  453b96:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453b9b:	e8 de 27 03 00       	call   48637e <_ZN6KMutexD1Ev@@Base+0x2ac72>
  453ba0:	48 89 c2             	mov    rdx,rax
  453ba3:	be 80 72 35 01       	mov    esi,0x1357280
  453ba8:	bf 06 00 00 00       	mov    edi,0x6
  453bad:	b8 00 00 00 00       	mov    eax,0x0
  453bb2:	e8 e5 c6 b0 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  453bb7:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453bba:	89 c6                	mov    esi,eax
  453bbc:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453bc1:	e8 c2 7b 00 00       	call   45b788 <_ZN6KMutexD1Ev@@Base+0x7c>
  453bc6:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  453bc9:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  453bcd:	7e 6b                	jle    453c3a <_ZNSaIcED1Ev@plt+0x7962>
  453bcf:	c6 85 30 ff ff ff 00 	mov    BYTE PTR [rbp-0xd0],0x0
  453bd6:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  453bd9:	48 63 c8             	movsxd rcx,eax
  453bdc:	48 8d 95 30 ff ff ff 	lea    rdx,[rbp-0xd0]
  453be3:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  453bea:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  453bf1:	be 00 00 00 00       	mov    esi,0x0
  453bf6:	48 89 c7             	mov    rdi,rax
  453bf9:	e8 58 19 22 00       	call   675556 <_ZN16iCoreServerShellD1Ev@@Base+0x1836>
  453bfe:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453c01:	89 c6                	mov    esi,eax
  453c03:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453c08:	e8 bd 7f 04 00       	call   49bbca <_ZN6KMutexD1Ev@@Base+0x404be>
  453c0d:	89 c3                	mov    ebx,eax
  453c0f:	48 8d 8d 30 ff ff ff 	lea    rcx,[rbp-0xd0]
  453c16:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  453c19:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  453c1c:	41 89 d9             	mov    r9d,ebx
  453c1f:	49 89 c8             	mov    r8,rcx
  453c22:	89 d1                	mov    ecx,edx
  453c24:	89 c2                	mov    edx,eax
  453c26:	be b8 72 35 01       	mov    esi,0x13572b8
  453c2b:	bf 06 00 00 00       	mov    edi,0x6
  453c30:	b8 00 00 00 00       	mov    eax,0x0
  453c35:	e8 62 c6 b0 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  453c3a:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453c3d:	ba 01 00 00 00       	mov    edx,0x1
  453c42:	89 c6                	mov    esi,eax
  453c44:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453c49:	e8 92 80 04 00       	call   49bce0 <_ZN6KMutexD1Ev@@Base+0x405d4>
  453c4e:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453c51:	89 c1                	mov    ecx,eax
  453c53:	ba 93 7c 35 01       	mov    edx,0x1357c93
  453c58:	be 00 73 35 01       	mov    esi,0x1357300
  453c5d:	bf 07 00 00 00       	mov    edi,0x7
  453c62:	b8 00 00 00 00       	mov    eax,0x0
  453c67:	e8 30 c6 b0 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  453c6c:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453c6f:	89 c6                	mov    esi,eax
  453c71:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453c76:	e8 69 27 03 00       	call   4863e4 <_ZN6KMutexD1Ev@@Base+0x2acd8>
  453c7b:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453c7e:	89 c6                	mov    esi,eax
  453c80:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453c85:	e8 fe 7a 00 00       	call   45b788 <_ZN6KMutexD1Ev@@Base+0x7c>
  453c8a:	85 c0                	test   eax,eax
  453c8c:	0f 9f c0             	setg   al
  453c8f:	84 c0                	test   al,al
  453c91:	0f 84 5d 01 00 00    	je     453df4 <_ZNSaIcED1Ev@plt+0x7b1c>
  453c97:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  453c9e:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  453ca5:	48 85 c0             	test   rax,rax
  453ca8:	0f 84 31 01 00 00    	je     453ddf <_ZNSaIcED1Ev@plt+0x7b07>
  453cae:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453cb1:	89 c6                	mov    esi,eax
  453cb3:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453cb8:	e8 cb 7a 00 00       	call   45b788 <_ZN6KMutexD1Ev@@Base+0x7c>
  453cbd:	48 63 d0             	movsxd rdx,eax
  453cc0:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  453cc7:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  453cce:	b9 00 00 00 00       	mov    ecx,0x0
  453cd3:	be 04 00 00 00       	mov    esi,0x4
  453cd8:	48 89 c7             	mov    rdi,rax
  453cdb:	e8 76 18 22 00       	call   675556 <_ZN16iCoreServerShellD1Ev@@Base+0x1836>
  453ce0:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  453ce3:	83 7d d8 ff          	cmp    DWORD PTR [rbp-0x28],0xffffffff
  453ce7:	74 0c                	je     453cf5 <_ZNSaIcED1Ev@plt+0x7a1d>
  453ce9:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  453cec:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  453cef:	0f 84 ea 00 00 00    	je     453ddf <_ZNSaIcED1Ev@plt+0x7b07>
  453cf5:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453cf8:	89 c6                	mov    esi,eax
  453cfa:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453cff:	e8 6a 7e 04 00       	call   49bb6e <_ZN6KMutexD1Ev@@Base+0x40462>
  453d04:	85 c0                	test   eax,eax
  453d06:	0f 9f c0             	setg   al
  453d09:	84 c0                	test   al,al
  453d0b:	74 14                	je     453d21 <_ZNSaIcED1Ev@plt+0x7a49>
  453d0d:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453d10:	89 c6                	mov    esi,eax
  453d12:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453d17:	e8 32 81 04 00       	call   49be4e <_ZN6KMutexD1Ev@@Base+0x40742>
  453d1c:	e9 be 00 00 00       	jmp    453ddf <_ZNSaIcED1Ev@plt+0x7b07>
  453d21:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453d24:	ba 01 00 00 00       	mov    edx,0x1
  453d29:	89 c6                	mov    esi,eax
  453d2b:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453d30:	e8 ab 7f 04 00       	call   49bce0 <_ZN6KMutexD1Ev@@Base+0x405d4>
  453d35:	48 c7 85 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],0x0
  453d3c:	00 00 00 00 
  453d40:	48 c7 85 38 ff ff ff 	mov    QWORD PTR [rbp-0xc8],0x0
  453d47:	00 00 00 00 
  453d4b:	48 c7 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],0x0
  453d52:	00 00 00 00 
  453d56:	48 c7 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],0x0
  453d5d:	00 00 00 00 
  453d61:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453d64:	89 c6                	mov    esi,eax
  453d66:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453d6b:	e8 18 7a 00 00       	call   45b788 <_ZN6KMutexD1Ev@@Base+0x7c>
  453d70:	85 c0                	test   eax,eax
  453d72:	0f 9f c0             	setg   al
  453d75:	84 c0                	test   al,al
  453d77:	74 34                	je     453dad <_ZNSaIcED1Ev@plt+0x7ad5>
  453d79:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453d7c:	89 c6                	mov    esi,eax
  453d7e:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453d83:	e8 00 7a 00 00       	call   45b788 <_ZN6KMutexD1Ev@@Base+0x7c>
  453d88:	48 63 c8             	movsxd rcx,eax
  453d8b:	48 8d 95 30 ff ff ff 	lea    rdx,[rbp-0xd0]
  453d92:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  453d99:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  453da0:	be 00 00 00 00       	mov    esi,0x0
  453da5:	48 89 c7             	mov    rdi,rax
  453da8:	e8 a9 17 22 00       	call   675556 <_ZN16iCoreServerShellD1Ev@@Base+0x1836>
  453dad:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  453db0:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  453db7:	89 d1                	mov    ecx,edx
  453db9:	48 89 c2             	mov    rdx,rax
  453dbc:	be 28 73 35 01       	mov    esi,0x1357328
  453dc1:	bf 03 00 00 00       	mov    edi,0x3
  453dc6:	b8 00 00 00 00       	mov    eax,0x0
  453dcb:	e8 cc c4 b0 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  453dd0:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453dd3:	89 c6                	mov    esi,eax
  453dd5:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453dda:	e8 05 26 03 00       	call   4863e4 <_ZN6KMutexD1Ev@@Base+0x2acd8>
  453ddf:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  453de3:	74 0f                	je     453df4 <_ZNSaIcED1Ev@plt+0x7b1c>
  453de5:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  453de8:	89 c6                	mov    esi,eax
  453dea:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453def:	e8 54 7f 04 00       	call   49bd48 <_ZN6KMutexD1Ev@@Base+0x4063c>
  453df4:	83 45 c4 01          	add    DWORD PTR [rbp-0x3c],0x1
  453df8:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  453dff:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  453e02:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  453e05:	0f 9f c0             	setg   al
  453e08:	84 c0                	test   al,al
  453e0a:	0f 85 bf fc ff ff    	jne    453acf <_ZNSaIcED1Ev@plt+0x77f7>
  453e10:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  453e17:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  453e1a:	83 e0 01             	and    eax,0x1
  453e1d:	84 c0                	test   al,al
  453e1f:	74 0f                	je     453e30 <_ZNSaIcED1Ev@plt+0x7b58>
  453e21:	be ff ff ff ff       	mov    esi,0xffffffff
  453e26:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453e2b:	e8 0c 26 03 00       	call   48643c <_ZN6KMutexD1Ev@@Base+0x2ad30>
  453e30:	e8 a3 6f ff ff       	call   44add8 <clock@plt>
  453e35:	2b 45 b8             	sub    eax,DWORD PTR [rbp-0x48]
  453e38:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  453e3b:	e8 98 6f ff ff       	call   44add8 <clock@plt>
  453e40:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  453e43:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  453e46:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  453e49:	89 d1                	mov    ecx,edx
  453e4b:	29 c1                	sub    ecx,eax
  453e4d:	89 c8                	mov    eax,ecx
  453e4f:	3d 40 42 0f 00       	cmp    eax,0xf4240
  453e54:	0f 86 af 00 00 00    	jbe    453f09 <_ZNSaIcED1Ev@plt+0x7c31>
  453e5a:	c7 45 dc 0a 00 00 00 	mov    DWORD PTR [rbp-0x24],0xa
  453e61:	eb 25                	jmp    453e88 <_ZNSaIcED1Ev@plt+0x7bb0>
  453e63:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  453e66:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  453e69:	48 98                	cdqe
  453e6b:	8b 54 85 80          	mov    edx,DWORD PTR [rbp+rax*4-0x80]
  453e6f:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  453e72:	83 e8 01             	sub    eax,0x1
  453e75:	48 98                	cdqe
  453e77:	8b 44 85 80          	mov    eax,DWORD PTR [rbp+rax*4-0x80]
  453e7b:	29 c2                	sub    edx,eax
  453e7d:	48 63 c1             	movsxd rax,ecx
  453e80:	89 54 85 80          	mov    DWORD PTR [rbp+rax*4-0x80],edx
  453e84:	83 6d dc 01          	sub    DWORD PTR [rbp-0x24],0x1
  453e88:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  453e8c:	0f 9f c0             	setg   al
  453e8f:	84 c0                	test   al,al
  453e91:	75 d0                	jne    453e63 <_ZNSaIcED1Ev@plt+0x7b8b>
  453e93:	44 8b 4d a8          	mov    r9d,DWORD PTR [rbp-0x58]
  453e97:	44 8b 45 a4          	mov    r8d,DWORD PTR [rbp-0x5c]
  453e9b:	8b 7d a0             	mov    edi,DWORD PTR [rbp-0x60]
  453e9e:	8b 75 9c             	mov    esi,DWORD PTR [rbp-0x64]
  453ea1:	8b 5d 98             	mov    ebx,DWORD PTR [rbp-0x68]
  453ea4:	8b 4d 94             	mov    ecx,DWORD PTR [rbp-0x6c]
  453ea7:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  453eaa:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  453ead:	44 8b 65 88          	mov    r12d,DWORD PTR [rbp-0x78]
  453eb1:	44 8b 5d 84          	mov    r11d,DWORD PTR [rbp-0x7c]
  453eb5:	44 8b 55 b8          	mov    r10d,DWORD PTR [rbp-0x48]
  453eb9:	44 8b 6d c0          	mov    r13d,DWORD PTR [rbp-0x40]
  453ebd:	45 89 ee             	mov    r14d,r13d
  453ec0:	45 29 d6             	sub    r14d,r10d
  453ec3:	45 89 f2             	mov    r10d,r14d
  453ec6:	44 89 4c 24 38       	mov    DWORD PTR [rsp+0x38],r9d
  453ecb:	44 89 44 24 30       	mov    DWORD PTR [rsp+0x30],r8d
  453ed0:	89 7c 24 28          	mov    DWORD PTR [rsp+0x28],edi
  453ed4:	89 74 24 20          	mov    DWORD PTR [rsp+0x20],esi
  453ed8:	89 5c 24 18          	mov    DWORD PTR [rsp+0x18],ebx
  453edc:	89 4c 24 10          	mov    DWORD PTR [rsp+0x10],ecx
  453ee0:	89 54 24 08          	mov    DWORD PTR [rsp+0x8],edx
  453ee4:	89 04 24             	mov    DWORD PTR [rsp],eax
  453ee7:	45 89 e1             	mov    r9d,r12d
  453eea:	45 89 d8             	mov    r8d,r11d
  453eed:	44 89 d1             	mov    ecx,r10d
  453ef0:	ba 66 73 35 01       	mov    edx,0x1357366
  453ef5:	be 88 73 35 01       	mov    esi,0x1357388
  453efa:	bf 04 00 00 00       	mov    edi,0x4
  453eff:	b8 00 00 00 00       	mov    eax,0x0
  453f04:	e8 93 c3 b0 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  453f09:	bf c0 b8 f5 01       	mov    edi,0x1f5b8c0
  453f0e:	e8 3b 78 00 00       	call   45b74e <_ZN6KMutexD1Ev@@Base+0x42>
  453f13:	b8 01 00 00 00       	mov    eax,0x1
  453f18:	48 81 c4 00 01 00 00 	add    rsp,0x100
  453f1f:	5b                   	pop    rbx
  453f20:	41 5c                	pop    r12
  453f22:	41 5d                	pop    r13
  453f24:	41 5e                	pop    r14
  453f26:	c9                   	leave
  453f27:	c3                   	ret
