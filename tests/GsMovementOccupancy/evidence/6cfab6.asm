
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006cfab6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x57ac>:
  6cfab6:	55                   	push   rbp
  6cfab7:	48 89 e5             	mov    rbp,rsp
  6cfaba:	53                   	push   rbx
  6cfabb:	48 89 7d e0          	mov    QWORD PTR [rbp-0x20],rdi
  6cfabf:	89 75 dc             	mov    DWORD PTR [rbp-0x24],esi
  6cfac2:	89 55 d8             	mov    DWORD PTR [rbp-0x28],edx
  6cfac5:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  6cfac8:	44 89 45 d0          	mov    DWORD PTR [rbp-0x30],r8d
  6cfacc:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  6cfad3:	00 
  6cfad4:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6cfad8:	78 12                	js     6cfaec <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x57e2>
  6cfada:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6cfade:	7f 0c                	jg     6cfaec <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x57e2>
  6cfae0:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6cfae4:	78 06                	js     6cfaec <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x57e2>
  6cfae6:	83 7d d8 1f          	cmp    DWORD PTR [rbp-0x28],0x1f
  6cfaea:	7e 0a                	jle    6cfaf6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x57ec>
  6cfaec:	b8 00 00 00 00       	mov    eax,0x0
  6cfaf1:	e9 92 09 00 00       	jmp    6d0488 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x617e>
  6cfaf6:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6cfaf9:	83 f8 01             	cmp    eax,0x1
  6cfafc:	74 34                	je     6cfb32 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5828>
  6cfafe:	83 f8 01             	cmp    eax,0x1
  6cfb01:	7f 09                	jg     6cfb0c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5802>
  6cfb03:	85 c0                	test   eax,eax
  6cfb05:	74 18                	je     6cfb1f <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5815>
  6cfb07:	e9 1c 09 00 00       	jmp    6d0428 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x611e>
  6cfb0c:	83 f8 02             	cmp    eax,0x2
  6cfb0f:	74 34                	je     6cfb45 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x583b>
  6cfb11:	83 f8 03             	cmp    eax,0x3
  6cfb14:	0f 84 44 06 00 00    	je     6d015e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5e54>
  6cfb1a:	e9 09 09 00 00       	jmp    6d0428 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x611e>
  6cfb1f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6cfb23:	48 05 70 11 00 00    	add    rax,0x1170
  6cfb29:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6cfb2d:	e9 f6 08 00 00       	jmp    6d0428 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x611e>
  6cfb32:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6cfb36:	48 05 70 13 00 00    	add    rax,0x1370
  6cfb3c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6cfb40:	e9 e3 08 00 00       	jmp    6d0428 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x611e>
  6cfb45:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6cfb48:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfb4b:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6cfb4f:	48 98                	cdqe
  6cfb51:	48 63 c9             	movsxd rcx,ecx
  6cfb54:	48 c1 e1 04          	shl    rcx,0x4
  6cfb58:	48 01 ca             	add    rdx,rcx
  6cfb5b:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cfb5f:	48 05 70 11 00 00    	add    rax,0x1170
  6cfb65:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6cfb68:	3c ff                	cmp    al,0xff
  6cfb6a:	74 4f                	je     6cfbbb <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x58b1>
  6cfb6c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfb6f:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6cfb72:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cfb76:	48 63 ca             	movsxd rcx,edx
  6cfb79:	48 63 f0             	movsxd rsi,eax
  6cfb7c:	48 c1 e6 04          	shl    rsi,0x4
  6cfb80:	48 01 f3             	add    rbx,rsi
  6cfb83:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6cfb87:	48 81 c1 70 11 00 00 	add    rcx,0x1170
  6cfb8e:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6cfb91:	83 c1 01             	add    ecx,0x1
  6cfb94:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cfb98:	48 63 d2             	movsxd rdx,edx
  6cfb9b:	48 98                	cdqe
  6cfb9d:	48 c1 e0 04          	shl    rax,0x4
  6cfba1:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6cfba5:	48 01 d0             	add    rax,rdx
  6cfba8:	48 05 70 11 00 00    	add    rax,0x1170
  6cfbae:	88 08                	mov    BYTE PTR [rax],cl
  6cfbb0:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6cfbb4:	79 0f                	jns    6cfbc5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x58bb>
  6cfbb6:	e9 9b 00 00 00       	jmp    6cfc56 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x594c>
  6cfbbb:	b8 00 00 00 00       	mov    eax,0x0
  6cfbc0:	e9 c3 08 00 00       	jmp    6d0488 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x617e>
  6cfbc5:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6cfbc9:	0f 8f 87 00 00 00    	jg     6cfc56 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x594c>
  6cfbcf:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfbd2:	83 c0 01             	add    eax,0x1
  6cfbd5:	85 c0                	test   eax,eax
  6cfbd7:	78 7d                	js     6cfc56 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x594c>
  6cfbd9:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfbdc:	83 c0 01             	add    eax,0x1
  6cfbdf:	83 f8 1f             	cmp    eax,0x1f
  6cfbe2:	7f 72                	jg     6cfc56 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x594c>
  6cfbe4:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfbe7:	8d 48 01             	lea    ecx,[rax+0x1]
  6cfbea:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfbed:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6cfbf1:	48 98                	cdqe
  6cfbf3:	48 63 c9             	movsxd rcx,ecx
  6cfbf6:	48 c1 e1 04          	shl    rcx,0x4
  6cfbfa:	48 01 ca             	add    rdx,rcx
  6cfbfd:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cfc01:	48 05 70 15 00 00    	add    rax,0x1570
  6cfc07:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6cfc0a:	3c ff                	cmp    al,0xff
  6cfc0c:	74 48                	je     6cfc56 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x594c>
  6cfc0e:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfc11:	8d 50 01             	lea    edx,[rax+0x1]
  6cfc14:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfc17:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cfc1b:	48 63 c8             	movsxd rcx,eax
  6cfc1e:	48 63 f2             	movsxd rsi,edx
  6cfc21:	48 c1 e6 04          	shl    rsi,0x4
  6cfc25:	48 01 f3             	add    rbx,rsi
  6cfc28:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6cfc2c:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6cfc33:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6cfc36:	83 c1 01             	add    ecx,0x1
  6cfc39:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cfc3d:	48 98                	cdqe
  6cfc3f:	48 63 d2             	movsxd rdx,edx
  6cfc42:	48 c1 e2 04          	shl    rdx,0x4
  6cfc46:	48 8d 14 13          	lea    rdx,[rbx+rdx*1]
  6cfc4a:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cfc4e:	48 05 70 15 00 00    	add    rax,0x1570
  6cfc54:	88 08                	mov    BYTE PTR [rax],cl
  6cfc56:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6cfc5a:	0f 88 91 00 00 00    	js     6cfcf1 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x59e7>
  6cfc60:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6cfc64:	0f 8f 87 00 00 00    	jg     6cfcf1 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x59e7>
  6cfc6a:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfc6d:	83 e8 01             	sub    eax,0x1
  6cfc70:	85 c0                	test   eax,eax
  6cfc72:	78 7d                	js     6cfcf1 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x59e7>
  6cfc74:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfc77:	83 e8 01             	sub    eax,0x1
  6cfc7a:	83 f8 1f             	cmp    eax,0x1f
  6cfc7d:	7f 72                	jg     6cfcf1 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x59e7>
  6cfc7f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfc82:	8d 48 ff             	lea    ecx,[rax-0x1]
  6cfc85:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfc88:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6cfc8c:	48 98                	cdqe
  6cfc8e:	48 63 c9             	movsxd rcx,ecx
  6cfc91:	48 c1 e1 04          	shl    rcx,0x4
  6cfc95:	48 01 ca             	add    rdx,rcx
  6cfc98:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cfc9c:	48 05 70 15 00 00    	add    rax,0x1570
  6cfca2:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6cfca5:	3c ff                	cmp    al,0xff
  6cfca7:	74 48                	je     6cfcf1 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x59e7>
  6cfca9:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfcac:	8d 50 ff             	lea    edx,[rax-0x1]
  6cfcaf:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfcb2:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cfcb6:	48 63 c8             	movsxd rcx,eax
  6cfcb9:	48 63 f2             	movsxd rsi,edx
  6cfcbc:	48 c1 e6 04          	shl    rsi,0x4
  6cfcc0:	48 01 f3             	add    rbx,rsi
  6cfcc3:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6cfcc7:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6cfcce:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6cfcd1:	83 c1 01             	add    ecx,0x1
  6cfcd4:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cfcd8:	48 98                	cdqe
  6cfcda:	48 63 d2             	movsxd rdx,edx
  6cfcdd:	48 c1 e2 04          	shl    rdx,0x4
  6cfce1:	48 8d 14 13          	lea    rdx,[rbx+rdx*1]
  6cfce5:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cfce9:	48 05 70 15 00 00    	add    rax,0x1570
  6cfcef:	88 08                	mov    BYTE PTR [rax],cl
  6cfcf1:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6cfcf5:	78 7d                	js     6cfd74 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5a6a>
  6cfcf7:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6cfcfb:	7f 77                	jg     6cfd74 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5a6a>
  6cfcfd:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6cfd01:	78 71                	js     6cfd74 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5a6a>
  6cfd03:	83 7d d8 1f          	cmp    DWORD PTR [rbp-0x28],0x1f
  6cfd07:	7f 6b                	jg     6cfd74 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5a6a>
  6cfd09:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6cfd0c:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfd0f:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6cfd13:	48 98                	cdqe
  6cfd15:	48 63 c9             	movsxd rcx,ecx
  6cfd18:	48 c1 e1 04          	shl    rcx,0x4
  6cfd1c:	48 01 ca             	add    rdx,rcx
  6cfd1f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cfd23:	48 05 70 15 00 00    	add    rax,0x1570
  6cfd29:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6cfd2c:	3c ff                	cmp    al,0xff
  6cfd2e:	74 44                	je     6cfd74 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5a6a>
  6cfd30:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfd33:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6cfd36:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cfd3a:	48 63 ca             	movsxd rcx,edx
  6cfd3d:	48 63 f0             	movsxd rsi,eax
  6cfd40:	48 c1 e6 04          	shl    rsi,0x4
  6cfd44:	48 01 f3             	add    rbx,rsi
  6cfd47:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6cfd4b:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6cfd52:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6cfd55:	83 c1 01             	add    ecx,0x1
  6cfd58:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cfd5c:	48 63 d2             	movsxd rdx,edx
  6cfd5f:	48 98                	cdqe
  6cfd61:	48 c1 e0 04          	shl    rax,0x4
  6cfd65:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6cfd69:	48 01 d0             	add    rax,rdx
  6cfd6c:	48 05 70 15 00 00    	add    rax,0x1570
  6cfd72:	88 08                	mov    BYTE PTR [rax],cl
  6cfd74:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfd77:	83 c0 01             	add    eax,0x1
  6cfd7a:	85 c0                	test   eax,eax
  6cfd7c:	0f 88 9f 00 00 00    	js     6cfe21 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5b17>
  6cfd82:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfd85:	83 c0 01             	add    eax,0x1
  6cfd88:	83 f8 0f             	cmp    eax,0xf
  6cfd8b:	0f 8f 90 00 00 00    	jg     6cfe21 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5b17>
  6cfd91:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfd94:	83 c0 01             	add    eax,0x1
  6cfd97:	85 c0                	test   eax,eax
  6cfd99:	0f 88 82 00 00 00    	js     6cfe21 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5b17>
  6cfd9f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfda2:	83 c0 01             	add    eax,0x1
  6cfda5:	83 f8 1f             	cmp    eax,0x1f
  6cfda8:	7f 77                	jg     6cfe21 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5b17>
  6cfdaa:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfdad:	8d 48 01             	lea    ecx,[rax+0x1]
  6cfdb0:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfdb3:	83 c0 01             	add    eax,0x1
  6cfdb6:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6cfdba:	48 98                	cdqe
  6cfdbc:	48 63 c9             	movsxd rcx,ecx
  6cfdbf:	48 c1 e1 04          	shl    rcx,0x4
  6cfdc3:	48 01 ca             	add    rdx,rcx
  6cfdc6:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cfdca:	48 05 70 15 00 00    	add    rax,0x1570
  6cfdd0:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6cfdd3:	3c ff                	cmp    al,0xff
  6cfdd5:	74 4a                	je     6cfe21 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5b17>
  6cfdd7:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfdda:	83 c0 01             	add    eax,0x1
  6cfddd:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6cfde0:	83 c2 01             	add    edx,0x1
  6cfde3:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cfde7:	48 63 ca             	movsxd rcx,edx
  6cfdea:	48 63 f0             	movsxd rsi,eax
  6cfded:	48 c1 e6 04          	shl    rsi,0x4
  6cfdf1:	48 01 f3             	add    rbx,rsi
  6cfdf4:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6cfdf8:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6cfdff:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6cfe02:	83 c1 01             	add    ecx,0x1
  6cfe05:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cfe09:	48 63 d2             	movsxd rdx,edx
  6cfe0c:	48 98                	cdqe
  6cfe0e:	48 c1 e0 04          	shl    rax,0x4
  6cfe12:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6cfe16:	48 01 d0             	add    rax,rdx
  6cfe19:	48 05 70 15 00 00    	add    rax,0x1570
  6cfe1f:	88 08                	mov    BYTE PTR [rax],cl
  6cfe21:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfe24:	83 c0 01             	add    eax,0x1
  6cfe27:	85 c0                	test   eax,eax
  6cfe29:	0f 88 9f 00 00 00    	js     6cfece <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5bc4>
  6cfe2f:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfe32:	83 c0 01             	add    eax,0x1
  6cfe35:	83 f8 0f             	cmp    eax,0xf
  6cfe38:	0f 8f 90 00 00 00    	jg     6cfece <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5bc4>
  6cfe3e:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfe41:	83 e8 01             	sub    eax,0x1
  6cfe44:	85 c0                	test   eax,eax
  6cfe46:	0f 88 82 00 00 00    	js     6cfece <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5bc4>
  6cfe4c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfe4f:	83 e8 01             	sub    eax,0x1
  6cfe52:	83 f8 1f             	cmp    eax,0x1f
  6cfe55:	7f 77                	jg     6cfece <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5bc4>
  6cfe57:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfe5a:	8d 48 ff             	lea    ecx,[rax-0x1]
  6cfe5d:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfe60:	83 c0 01             	add    eax,0x1
  6cfe63:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6cfe67:	48 98                	cdqe
  6cfe69:	48 63 c9             	movsxd rcx,ecx
  6cfe6c:	48 c1 e1 04          	shl    rcx,0x4
  6cfe70:	48 01 ca             	add    rdx,rcx
  6cfe73:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cfe77:	48 05 70 15 00 00    	add    rax,0x1570
  6cfe7d:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6cfe80:	3c ff                	cmp    al,0xff
  6cfe82:	74 4a                	je     6cfece <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5bc4>
  6cfe84:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cfe87:	83 e8 01             	sub    eax,0x1
  6cfe8a:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6cfe8d:	83 c2 01             	add    edx,0x1
  6cfe90:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cfe94:	48 63 ca             	movsxd rcx,edx
  6cfe97:	48 63 f0             	movsxd rsi,eax
  6cfe9a:	48 c1 e6 04          	shl    rsi,0x4
  6cfe9e:	48 01 f3             	add    rbx,rsi
  6cfea1:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6cfea5:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6cfeac:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6cfeaf:	83 c1 01             	add    ecx,0x1
  6cfeb2:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cfeb6:	48 63 d2             	movsxd rdx,edx
  6cfeb9:	48 98                	cdqe
  6cfebb:	48 c1 e0 04          	shl    rax,0x4
  6cfebf:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6cfec3:	48 01 d0             	add    rax,rdx
  6cfec6:	48 05 70 15 00 00    	add    rax,0x1570
  6cfecc:	88 08                	mov    BYTE PTR [rax],cl
  6cfece:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfed1:	83 c0 01             	add    eax,0x1
  6cfed4:	85 c0                	test   eax,eax
  6cfed6:	0f 88 88 00 00 00    	js     6cff64 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5c5a>
  6cfedc:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfedf:	83 c0 01             	add    eax,0x1
  6cfee2:	83 f8 0f             	cmp    eax,0xf
  6cfee5:	7f 7d                	jg     6cff64 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5c5a>
  6cfee7:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6cfeeb:	78 77                	js     6cff64 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5c5a>
  6cfeed:	83 7d d8 1f          	cmp    DWORD PTR [rbp-0x28],0x1f
  6cfef1:	7f 71                	jg     6cff64 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5c5a>
  6cfef3:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6cfef6:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cfef9:	83 c0 01             	add    eax,0x1
  6cfefc:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6cff00:	48 98                	cdqe
  6cff02:	48 63 c9             	movsxd rcx,ecx
  6cff05:	48 c1 e1 04          	shl    rcx,0x4
  6cff09:	48 01 ca             	add    rdx,rcx
  6cff0c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cff10:	48 05 70 15 00 00    	add    rax,0x1570
  6cff16:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6cff19:	3c ff                	cmp    al,0xff
  6cff1b:	74 47                	je     6cff64 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5c5a>
  6cff1d:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cff20:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6cff23:	83 c2 01             	add    edx,0x1
  6cff26:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cff2a:	48 63 ca             	movsxd rcx,edx
  6cff2d:	48 63 f0             	movsxd rsi,eax
  6cff30:	48 c1 e6 04          	shl    rsi,0x4
  6cff34:	48 01 f3             	add    rbx,rsi
  6cff37:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6cff3b:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6cff42:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6cff45:	83 c1 01             	add    ecx,0x1
  6cff48:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cff4c:	48 63 d2             	movsxd rdx,edx
  6cff4f:	48 98                	cdqe
  6cff51:	48 c1 e0 04          	shl    rax,0x4
  6cff55:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6cff59:	48 01 d0             	add    rax,rdx
  6cff5c:	48 05 70 15 00 00    	add    rax,0x1570
  6cff62:	88 08                	mov    BYTE PTR [rax],cl
  6cff64:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cff67:	83 e8 01             	sub    eax,0x1
  6cff6a:	85 c0                	test   eax,eax
  6cff6c:	0f 88 9f 00 00 00    	js     6d0011 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5d07>
  6cff72:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cff75:	83 e8 01             	sub    eax,0x1
  6cff78:	83 f8 0f             	cmp    eax,0xf
  6cff7b:	0f 8f 90 00 00 00    	jg     6d0011 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5d07>
  6cff81:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cff84:	83 c0 01             	add    eax,0x1
  6cff87:	85 c0                	test   eax,eax
  6cff89:	0f 88 82 00 00 00    	js     6d0011 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5d07>
  6cff8f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cff92:	83 c0 01             	add    eax,0x1
  6cff95:	83 f8 1f             	cmp    eax,0x1f
  6cff98:	7f 77                	jg     6d0011 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5d07>
  6cff9a:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cff9d:	8d 48 01             	lea    ecx,[rax+0x1]
  6cffa0:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6cffa3:	83 e8 01             	sub    eax,0x1
  6cffa6:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6cffaa:	48 98                	cdqe
  6cffac:	48 63 c9             	movsxd rcx,ecx
  6cffaf:	48 c1 e1 04          	shl    rcx,0x4
  6cffb3:	48 01 ca             	add    rdx,rcx
  6cffb6:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cffba:	48 05 70 15 00 00    	add    rax,0x1570
  6cffc0:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6cffc3:	3c ff                	cmp    al,0xff
  6cffc5:	74 4a                	je     6d0011 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5d07>
  6cffc7:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6cffca:	83 c0 01             	add    eax,0x1
  6cffcd:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6cffd0:	83 ea 01             	sub    edx,0x1
  6cffd3:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cffd7:	48 63 ca             	movsxd rcx,edx
  6cffda:	48 63 f0             	movsxd rsi,eax
  6cffdd:	48 c1 e6 04          	shl    rsi,0x4
  6cffe1:	48 01 f3             	add    rbx,rsi
  6cffe4:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6cffe8:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6cffef:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6cfff2:	83 c1 01             	add    ecx,0x1
  6cfff5:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6cfff9:	48 63 d2             	movsxd rdx,edx
  6cfffc:	48 98                	cdqe
  6cfffe:	48 c1 e0 04          	shl    rax,0x4
  6d0002:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6d0006:	48 01 d0             	add    rax,rdx
  6d0009:	48 05 70 15 00 00    	add    rax,0x1570
  6d000f:	88 08                	mov    BYTE PTR [rax],cl
  6d0011:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0014:	83 e8 01             	sub    eax,0x1
  6d0017:	85 c0                	test   eax,eax
  6d0019:	0f 88 9f 00 00 00    	js     6d00be <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5db4>
  6d001f:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0022:	83 e8 01             	sub    eax,0x1
  6d0025:	83 f8 0f             	cmp    eax,0xf
  6d0028:	0f 8f 90 00 00 00    	jg     6d00be <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5db4>
  6d002e:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0031:	83 e8 01             	sub    eax,0x1
  6d0034:	85 c0                	test   eax,eax
  6d0036:	0f 88 82 00 00 00    	js     6d00be <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5db4>
  6d003c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d003f:	83 e8 01             	sub    eax,0x1
  6d0042:	83 f8 1f             	cmp    eax,0x1f
  6d0045:	7f 77                	jg     6d00be <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5db4>
  6d0047:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d004a:	8d 48 ff             	lea    ecx,[rax-0x1]
  6d004d:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0050:	83 e8 01             	sub    eax,0x1
  6d0053:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6d0057:	48 98                	cdqe
  6d0059:	48 63 c9             	movsxd rcx,ecx
  6d005c:	48 c1 e1 04          	shl    rcx,0x4
  6d0060:	48 01 ca             	add    rdx,rcx
  6d0063:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d0067:	48 05 70 15 00 00    	add    rax,0x1570
  6d006d:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d0070:	3c ff                	cmp    al,0xff
  6d0072:	74 4a                	je     6d00be <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5db4>
  6d0074:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0077:	83 e8 01             	sub    eax,0x1
  6d007a:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d007d:	83 ea 01             	sub    edx,0x1
  6d0080:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d0084:	48 63 ca             	movsxd rcx,edx
  6d0087:	48 63 f0             	movsxd rsi,eax
  6d008a:	48 c1 e6 04          	shl    rsi,0x4
  6d008e:	48 01 f3             	add    rbx,rsi
  6d0091:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6d0095:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6d009c:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6d009f:	83 c1 01             	add    ecx,0x1
  6d00a2:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d00a6:	48 63 d2             	movsxd rdx,edx
  6d00a9:	48 98                	cdqe
  6d00ab:	48 c1 e0 04          	shl    rax,0x4
  6d00af:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6d00b3:	48 01 d0             	add    rax,rdx
  6d00b6:	48 05 70 15 00 00    	add    rax,0x1570
  6d00bc:	88 08                	mov    BYTE PTR [rax],cl
  6d00be:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d00c1:	83 e8 01             	sub    eax,0x1
  6d00c4:	85 c0                	test   eax,eax
  6d00c6:	0f 88 88 00 00 00    	js     6d0154 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5e4a>
  6d00cc:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d00cf:	83 e8 01             	sub    eax,0x1
  6d00d2:	83 f8 0f             	cmp    eax,0xf
  6d00d5:	7f 7d                	jg     6d0154 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5e4a>
  6d00d7:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6d00db:	78 77                	js     6d0154 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5e4a>
  6d00dd:	83 7d d8 1f          	cmp    DWORD PTR [rbp-0x28],0x1f
  6d00e1:	7f 71                	jg     6d0154 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5e4a>
  6d00e3:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6d00e6:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d00e9:	83 e8 01             	sub    eax,0x1
  6d00ec:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6d00f0:	48 98                	cdqe
  6d00f2:	48 63 c9             	movsxd rcx,ecx
  6d00f5:	48 c1 e1 04          	shl    rcx,0x4
  6d00f9:	48 01 ca             	add    rdx,rcx
  6d00fc:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d0100:	48 05 70 15 00 00    	add    rax,0x1570
  6d0106:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d0109:	3c ff                	cmp    al,0xff
  6d010b:	74 47                	je     6d0154 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5e4a>
  6d010d:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0110:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d0113:	83 ea 01             	sub    edx,0x1
  6d0116:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d011a:	48 63 ca             	movsxd rcx,edx
  6d011d:	48 63 f0             	movsxd rsi,eax
  6d0120:	48 c1 e6 04          	shl    rsi,0x4
  6d0124:	48 01 f3             	add    rbx,rsi
  6d0127:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6d012b:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6d0132:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6d0135:	83 c1 01             	add    ecx,0x1
  6d0138:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d013c:	48 63 d2             	movsxd rdx,edx
  6d013f:	48 98                	cdqe
  6d0141:	48 c1 e0 04          	shl    rax,0x4
  6d0145:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6d0149:	48 01 d0             	add    rax,rdx
  6d014c:	48 05 70 15 00 00    	add    rax,0x1570
  6d0152:	88 08                	mov    BYTE PTR [rax],cl
  6d0154:	b8 01 00 00 00       	mov    eax,0x1
  6d0159:	e9 2a 03 00 00       	jmp    6d0488 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x617e>
  6d015e:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6d0162:	78 43                	js     6d01a7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5e9d>
  6d0164:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6d0168:	7f 3d                	jg     6d01a7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5e9d>
  6d016a:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d016d:	83 c0 01             	add    eax,0x1
  6d0170:	85 c0                	test   eax,eax
  6d0172:	78 33                	js     6d01a7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5e9d>
  6d0174:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0177:	83 c0 01             	add    eax,0x1
  6d017a:	83 f8 1f             	cmp    eax,0x1f
  6d017d:	7f 28                	jg     6d01a7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5e9d>
  6d017f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0182:	8d 48 01             	lea    ecx,[rax+0x1]
  6d0185:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d0188:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d018c:	48 63 d2             	movsxd rdx,edx
  6d018f:	48 63 c9             	movsxd rcx,ecx
  6d0192:	48 c1 e1 04          	shl    rcx,0x4
  6d0196:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d019a:	48 8d 8a dc 05 00 00 	lea    rcx,[rdx+0x5dc]
  6d01a1:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6d01a4:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  6d01a7:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6d01ab:	78 43                	js     6d01f0 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5ee6>
  6d01ad:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6d01b1:	7f 3d                	jg     6d01f0 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5ee6>
  6d01b3:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d01b6:	83 e8 01             	sub    eax,0x1
  6d01b9:	85 c0                	test   eax,eax
  6d01bb:	78 33                	js     6d01f0 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5ee6>
  6d01bd:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d01c0:	83 e8 01             	sub    eax,0x1
  6d01c3:	83 f8 1f             	cmp    eax,0x1f
  6d01c6:	7f 28                	jg     6d01f0 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5ee6>
  6d01c8:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d01cb:	8d 48 ff             	lea    ecx,[rax-0x1]
  6d01ce:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d01d1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d01d5:	48 63 d2             	movsxd rdx,edx
  6d01d8:	48 63 c9             	movsxd rcx,ecx
  6d01db:	48 c1 e1 04          	shl    rcx,0x4
  6d01df:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d01e3:	48 8d 8a dc 05 00 00 	lea    rcx,[rdx+0x5dc]
  6d01ea:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6d01ed:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  6d01f0:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6d01f4:	78 37                	js     6d022d <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5f23>
  6d01f6:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6d01fa:	7f 31                	jg     6d022d <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5f23>
  6d01fc:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6d0200:	78 2b                	js     6d022d <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5f23>
  6d0202:	83 7d d8 1f          	cmp    DWORD PTR [rbp-0x28],0x1f
  6d0206:	7f 25                	jg     6d022d <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5f23>
  6d0208:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6d020b:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d020e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d0212:	48 63 d2             	movsxd rdx,edx
  6d0215:	48 63 c9             	movsxd rcx,ecx
  6d0218:	48 c1 e1 04          	shl    rcx,0x4
  6d021c:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d0220:	48 8d 8a dc 05 00 00 	lea    rcx,[rdx+0x5dc]
  6d0227:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6d022a:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  6d022d:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0230:	83 c0 01             	add    eax,0x1
  6d0233:	85 c0                	test   eax,eax
  6d0235:	78 4b                	js     6d0282 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5f78>
  6d0237:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d023a:	83 c0 01             	add    eax,0x1
  6d023d:	83 f8 0f             	cmp    eax,0xf
  6d0240:	7f 40                	jg     6d0282 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5f78>
  6d0242:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0245:	83 c0 01             	add    eax,0x1
  6d0248:	85 c0                	test   eax,eax
  6d024a:	78 36                	js     6d0282 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5f78>
  6d024c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d024f:	83 c0 01             	add    eax,0x1
  6d0252:	83 f8 1f             	cmp    eax,0x1f
  6d0255:	7f 2b                	jg     6d0282 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5f78>
  6d0257:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d025a:	8d 48 01             	lea    ecx,[rax+0x1]
  6d025d:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0260:	8d 50 01             	lea    edx,[rax+0x1]
  6d0263:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d0267:	48 63 d2             	movsxd rdx,edx
  6d026a:	48 63 c9             	movsxd rcx,ecx
  6d026d:	48 c1 e1 04          	shl    rcx,0x4
  6d0271:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d0275:	48 8d 8a dc 05 00 00 	lea    rcx,[rdx+0x5dc]
  6d027c:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6d027f:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  6d0282:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0285:	83 c0 01             	add    eax,0x1
  6d0288:	85 c0                	test   eax,eax
  6d028a:	78 4b                	js     6d02d7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5fcd>
  6d028c:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d028f:	83 c0 01             	add    eax,0x1
  6d0292:	83 f8 0f             	cmp    eax,0xf
  6d0295:	7f 40                	jg     6d02d7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5fcd>
  6d0297:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d029a:	83 e8 01             	sub    eax,0x1
  6d029d:	85 c0                	test   eax,eax
  6d029f:	78 36                	js     6d02d7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5fcd>
  6d02a1:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d02a4:	83 e8 01             	sub    eax,0x1
  6d02a7:	83 f8 1f             	cmp    eax,0x1f
  6d02aa:	7f 2b                	jg     6d02d7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x5fcd>
  6d02ac:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d02af:	8d 48 ff             	lea    ecx,[rax-0x1]
  6d02b2:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d02b5:	8d 50 01             	lea    edx,[rax+0x1]
  6d02b8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d02bc:	48 63 d2             	movsxd rdx,edx
  6d02bf:	48 63 c9             	movsxd rcx,ecx
  6d02c2:	48 c1 e1 04          	shl    rcx,0x4
  6d02c6:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d02ca:	48 8d 8a dc 05 00 00 	lea    rcx,[rdx+0x5dc]
  6d02d1:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6d02d4:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  6d02d7:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d02da:	83 c0 01             	add    eax,0x1
  6d02dd:	85 c0                	test   eax,eax
  6d02df:	78 3f                	js     6d0320 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6016>
  6d02e1:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d02e4:	83 c0 01             	add    eax,0x1
  6d02e7:	83 f8 0f             	cmp    eax,0xf
  6d02ea:	7f 34                	jg     6d0320 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6016>
  6d02ec:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6d02f0:	78 2e                	js     6d0320 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6016>
  6d02f2:	83 7d d8 1f          	cmp    DWORD PTR [rbp-0x28],0x1f
  6d02f6:	7f 28                	jg     6d0320 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6016>
  6d02f8:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6d02fb:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d02fe:	8d 50 01             	lea    edx,[rax+0x1]
  6d0301:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d0305:	48 63 d2             	movsxd rdx,edx
  6d0308:	48 63 c9             	movsxd rcx,ecx
  6d030b:	48 c1 e1 04          	shl    rcx,0x4
  6d030f:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d0313:	48 8d 8a dc 05 00 00 	lea    rcx,[rdx+0x5dc]
  6d031a:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6d031d:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  6d0320:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0323:	83 e8 01             	sub    eax,0x1
  6d0326:	85 c0                	test   eax,eax
  6d0328:	78 4b                	js     6d0375 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x606b>
  6d032a:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d032d:	83 e8 01             	sub    eax,0x1
  6d0330:	83 f8 0f             	cmp    eax,0xf
  6d0333:	7f 40                	jg     6d0375 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x606b>
  6d0335:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0338:	83 c0 01             	add    eax,0x1
  6d033b:	85 c0                	test   eax,eax
  6d033d:	78 36                	js     6d0375 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x606b>
  6d033f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0342:	83 c0 01             	add    eax,0x1
  6d0345:	83 f8 1f             	cmp    eax,0x1f
  6d0348:	7f 2b                	jg     6d0375 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x606b>
  6d034a:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d034d:	8d 48 01             	lea    ecx,[rax+0x1]
  6d0350:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0353:	8d 50 ff             	lea    edx,[rax-0x1]
  6d0356:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d035a:	48 63 d2             	movsxd rdx,edx
  6d035d:	48 63 c9             	movsxd rcx,ecx
  6d0360:	48 c1 e1 04          	shl    rcx,0x4
  6d0364:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d0368:	48 8d 8a dc 05 00 00 	lea    rcx,[rdx+0x5dc]
  6d036f:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6d0372:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  6d0375:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0378:	83 e8 01             	sub    eax,0x1
  6d037b:	85 c0                	test   eax,eax
  6d037d:	78 4b                	js     6d03ca <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x60c0>
  6d037f:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0382:	83 e8 01             	sub    eax,0x1
  6d0385:	83 f8 0f             	cmp    eax,0xf
  6d0388:	7f 40                	jg     6d03ca <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x60c0>
  6d038a:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d038d:	83 e8 01             	sub    eax,0x1
  6d0390:	85 c0                	test   eax,eax
  6d0392:	78 36                	js     6d03ca <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x60c0>
  6d0394:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0397:	83 e8 01             	sub    eax,0x1
  6d039a:	83 f8 1f             	cmp    eax,0x1f
  6d039d:	7f 2b                	jg     6d03ca <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x60c0>
  6d039f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d03a2:	8d 48 ff             	lea    ecx,[rax-0x1]
  6d03a5:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d03a8:	8d 50 ff             	lea    edx,[rax-0x1]
  6d03ab:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d03af:	48 63 d2             	movsxd rdx,edx
  6d03b2:	48 63 c9             	movsxd rcx,ecx
  6d03b5:	48 c1 e1 04          	shl    rcx,0x4
  6d03b9:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d03bd:	48 8d 8a dc 05 00 00 	lea    rcx,[rdx+0x5dc]
  6d03c4:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6d03c7:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  6d03ca:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d03cd:	83 e8 01             	sub    eax,0x1
  6d03d0:	85 c0                	test   eax,eax
  6d03d2:	78 3f                	js     6d0413 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6109>
  6d03d4:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d03d7:	83 e8 01             	sub    eax,0x1
  6d03da:	83 f8 0f             	cmp    eax,0xf
  6d03dd:	7f 34                	jg     6d0413 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6109>
  6d03df:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6d03e3:	78 2e                	js     6d0413 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6109>
  6d03e5:	83 7d d8 1f          	cmp    DWORD PTR [rbp-0x28],0x1f
  6d03e9:	7f 28                	jg     6d0413 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6109>
  6d03eb:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6d03ee:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d03f1:	8d 50 ff             	lea    edx,[rax-0x1]
  6d03f4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d03f8:	48 63 d2             	movsxd rdx,edx
  6d03fb:	48 63 c9             	movsxd rcx,ecx
  6d03fe:	48 c1 e1 04          	shl    rcx,0x4
  6d0402:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d0406:	48 8d 8a dc 05 00 00 	lea    rcx,[rdx+0x5dc]
  6d040d:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6d0410:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  6d0413:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d0417:	c7 80 7c 1f 00 00 01 	mov    DWORD PTR [rax+0x1f7c],0x1
  6d041e:	00 00 00 
  6d0421:	b8 01 00 00 00       	mov    eax,0x1
  6d0426:	eb 60                	jmp    6d0488 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x617e>
  6d0428:	c6 45 f7 00          	mov    BYTE PTR [rbp-0x9],0x0
  6d042c:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6d0431:	74 50                	je     6d0483 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6179>
  6d0433:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0436:	48 98                	cdqe
  6d0438:	48 c1 e0 04          	shl    rax,0x4
  6d043c:	48 89 c2             	mov    rdx,rax
  6d043f:	48 03 55 e8          	add    rdx,QWORD PTR [rbp-0x18]
  6d0443:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0446:	48 98                	cdqe
  6d0448:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  6d044c:	88 45 f7             	mov    BYTE PTR [rbp-0x9],al
  6d044f:	80 7d f7 ff          	cmp    BYTE PTR [rbp-0x9],0xff
  6d0453:	75 07                	jne    6d045c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6152>
  6d0455:	b8 00 00 00 00       	mov    eax,0x0
  6d045a:	eb 2c                	jmp    6d0488 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x617e>
  6d045c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d045f:	48 98                	cdqe
  6d0461:	48 c1 e0 04          	shl    rax,0x4
  6d0465:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  6d0469:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d046c:	48 63 ca             	movsxd rcx,edx
  6d046f:	0f b6 0c 08          	movzx  ecx,BYTE PTR [rax+rcx*1]
  6d0473:	83 c1 01             	add    ecx,0x1
  6d0476:	48 63 d2             	movsxd rdx,edx
  6d0479:	88 0c 10             	mov    BYTE PTR [rax+rdx*1],cl
  6d047c:	b8 01 00 00 00       	mov    eax,0x1
  6d0481:	eb 05                	jmp    6d0488 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x617e>
  6d0483:	b8 00 00 00 00       	mov    eax,0x0
  6d0488:	5b                   	pop    rbx
  6d0489:	c9                   	leave
  6d048a:	c3                   	ret
