
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006cf854 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x554a>:
  6cf854:	55                   	push   rbp
  6cf855:	48 89 e5             	mov    rbp,rsp
  6cf858:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6cf85c:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6cf85f:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  6cf862:	89 4d dc             	mov    DWORD PTR [rbp-0x24],ecx
  6cf865:	44 89 45 d8          	mov    DWORD PTR [rbp-0x28],r8d
  6cf869:	44 89 4d d4          	mov    DWORD PTR [rbp-0x2c],r9d
  6cf86d:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  6cf874:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  6cf877:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6cf87a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cf87e:	48 63 d2             	movsxd rdx,edx
  6cf881:	48 63 c9             	movsxd rcx,ecx
  6cf884:	48 c1 e1 05          	shl    rcx,0x5
  6cf888:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6cf88c:	48 83 c2 5c          	add    rdx,0x5c
  6cf890:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  6cf893:	83 e0 0f             	and    eax,0xf
  6cf896:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  6cf899:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  6cf89c:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6cf89f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cf8a3:	48 63 d2             	movsxd rdx,edx
  6cf8a6:	48 63 c9             	movsxd rcx,ecx
  6cf8a9:	48 c1 e1 05          	shl    rcx,0x5
  6cf8ad:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6cf8b1:	48 83 c2 5c          	add    rdx,0x5c
  6cf8b5:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  6cf8b8:	c1 f8 04             	sar    eax,0x4
  6cf8bb:	83 e0 0f             	and    eax,0xf
  6cf8be:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  6cf8c1:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  6cf8c5:	75 6c                	jne    6cf933 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5629>
  6cf8c7:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  6cf8cb:	74 5f                	je     6cf92c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5622>
  6cf8cd:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  6cf8d0:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6cf8d3:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6cf8d7:	48 98                	cdqe
  6cf8d9:	48 63 c9             	movsxd rcx,ecx
  6cf8dc:	48 c1 e1 04          	shl    rcx,0x4
  6cf8e0:	48 01 ca             	add    rdx,rcx
  6cf8e3:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cf8e7:	48 05 70 15 00 00    	add    rax,0x1570
  6cf8ed:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6cf8f0:	84 c0                	test   al,al
  6cf8f2:	74 0a                	je     6cf8fe <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x55f4>
  6cf8f4:	b8 05 00 00 00       	mov    eax,0x5
  6cf8f9:	e9 a7 00 00 00       	jmp    6cf9a5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x569b>
  6cf8fe:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  6cf901:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6cf904:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6cf908:	48 98                	cdqe
  6cf90a:	48 63 c9             	movsxd rcx,ecx
  6cf90d:	48 c1 e1 04          	shl    rcx,0x4
  6cf911:	48 01 ca             	add    rdx,rcx
  6cf914:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cf918:	48 05 70 11 00 00    	add    rax,0x1170
  6cf91e:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6cf921:	84 c0                	test   al,al
  6cf923:	74 07                	je     6cf92c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5622>
  6cf925:	b8 04 00 00 00       	mov    eax,0x4
  6cf92a:	eb 79                	jmp    6cf9a5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x569b>
  6cf92c:	b8 00 00 00 00       	mov    eax,0x0
  6cf931:	eb 72                	jmp    6cf9a5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x569b>
  6cf933:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  6cf936:	83 f8 03             	cmp    eax,0x3
  6cf939:	74 2d                	je     6cf968 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x565e>
  6cf93b:	83 f8 03             	cmp    eax,0x3
  6cf93e:	7f 07                	jg     6cf947 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x563d>
  6cf940:	83 f8 02             	cmp    eax,0x2
  6cf943:	74 0e                	je     6cf953 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5649>
  6cf945:	eb 5b                	jmp    6cf9a2 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5698>
  6cf947:	83 f8 04             	cmp    eax,0x4
  6cf94a:	74 2b                	je     6cf977 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x566d>
  6cf94c:	83 f8 05             	cmp    eax,0x5
  6cf94f:	74 35                	je     6cf986 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x567c>
  6cf951:	eb 4f                	jmp    6cf9a2 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5698>
  6cf953:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cf956:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6cf959:	8d 04 02             	lea    eax,[rdx+rax*1]
  6cf95c:	83 f8 20             	cmp    eax,0x20
  6cf95f:	7e 3a                	jle    6cf99b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5691>
  6cf961:	b8 00 00 00 00       	mov    eax,0x0
  6cf966:	eb 3d                	jmp    6cf9a5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x569b>
  6cf968:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cf96b:	3b 45 d8             	cmp    eax,DWORD PTR [rbp-0x28]
  6cf96e:	7d 2e                	jge    6cf99e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5694>
  6cf970:	b8 00 00 00 00       	mov    eax,0x0
  6cf975:	eb 2e                	jmp    6cf9a5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x569b>
  6cf977:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cf97a:	3b 45 d8             	cmp    eax,DWORD PTR [rbp-0x28]
  6cf97d:	7e 22                	jle    6cf9a1 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5697>
  6cf97f:	b8 00 00 00 00       	mov    eax,0x0
  6cf984:	eb 1f                	jmp    6cf9a5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x569b>
  6cf986:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cf989:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6cf98c:	8d 04 02             	lea    eax,[rdx+rax*1]
  6cf98f:	83 f8 1f             	cmp    eax,0x1f
  6cf992:	7f 0e                	jg     6cf9a2 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5698>
  6cf994:	b8 00 00 00 00       	mov    eax,0x0
  6cf999:	eb 0a                	jmp    6cf9a5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x569b>
  6cf99b:	90                   	nop
  6cf99c:	eb 04                	jmp    6cf9a2 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5698>
  6cf99e:	90                   	nop
  6cf99f:	eb 01                	jmp    6cf9a2 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5698>
  6cf9a1:	90                   	nop
  6cf9a2:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6cf9a5:	c9                   	leave
  6cf9a6:	c3                   	ret
