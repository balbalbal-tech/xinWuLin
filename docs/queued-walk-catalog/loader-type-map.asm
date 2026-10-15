  6bed0e:	55                   	push   rbp
  6bed0f:	48 89 e5             	mov    rbp,rsp
  6bed12:	41 56                	push   r14
  6bed14:	41 55                	push   r13
  6bed16:	41 54                	push   r12
  6bed18:	53                   	push   rbx
  6bed19:	48 81 ec 70 01 00 00 	sub    rsp,0x170
  6bed20:	48 89 bd 88 fe ff ff 	mov    QWORD PTR [rbp-0x178],rdi
  6bed27:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bed2e:	48 89 c7             	mov    rdi,rax
  6bed31:	e8 de f8 ff ff       	call   6be614 <_ZN13KSkillManagerD1Ev@@Base+0x318>
  6bed36:	ba 00 00 00 00       	mov    edx,0x0
  6bed3b:	be 00 00 00 00       	mov    esi,0x0
  6bed40:	48 8d 3d 99 2f d0 00 	lea    rdi,[rip+0xd02f99]        # 13c1ce0 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x80>
  6bed47:	e8 88 b3 89 00       	call   f5a0d4 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x120>
  6bed4c:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bed53:	48 89 82 f0 00 00 00 	mov    QWORD PTR [rdx+0xf0],rax
  6bed5a:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bed61:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bed68:	48 85 c0             	test   rax,rax
  6bed6b:	75 1b                	jne    6bed88 <_ZN13KSkillManagerD1Ev@@Base+0xa8c>
  6bed6d:	48 8d 3d 8c 2f d0 00 	lea    rdi,[rip+0xd02f8c]        # 13c1d00 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xa0>
  6bed74:	b8 00 00 00 00       	mov    eax,0x0
  6bed79:	e8 ea c0 d8 ff       	call   44ae68 <printf@plt>
  6bed7e:	bb 00 00 00 00       	mov    ebx,0x0
  6bed83:	e9 a5 13 00 00       	jmp    6c012d <_ZN13KSkillManagerD1Ev@@Base+0x1e31>
  6bed88:	ba 00 00 00 00       	mov    edx,0x0
  6bed8d:	be 00 00 00 00       	mov    esi,0x0
  6bed92:	48 8d 3d 8f 2f d0 00 	lea    rdi,[rip+0xd02f8f]        # 13c1d28 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xc8>
  6bed99:	e8 36 b3 89 00       	call   f5a0d4 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x120>
  6bed9e:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6beda5:	48 89 82 f8 00 00 00 	mov    QWORD PTR [rdx+0xf8],rax
  6bedac:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bedb3:	48 8b 80 f8 00 00 00 	mov    rax,QWORD PTR [rax+0xf8]
  6bedba:	48 85 c0             	test   rax,rax
  6bedbd:	75 1b                	jne    6bedda <_ZN13KSkillManagerD1Ev@@Base+0xade>
  6bedbf:	48 8d 3d 8a 2f d0 00 	lea    rdi,[rip+0xd02f8a]        # 13c1d50 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xf0>
  6bedc6:	b8 00 00 00 00       	mov    eax,0x0
  6bedcb:	e8 98 c0 d8 ff       	call   44ae68 <printf@plt>
  6bedd0:	bb 00 00 00 00       	mov    ebx,0x0
  6bedd5:	e9 53 13 00 00       	jmp    6c012d <_ZN13KSkillManagerD1Ev@@Base+0x1e31>
  6bedda:	ba 00 00 00 00       	mov    edx,0x0
  6beddf:	be 00 00 00 00       	mov    esi,0x0
  6bede4:	48 8d 3d 95 2f d0 00 	lea    rdi,[rip+0xd02f95]        # 13c1d80 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x120>
  6bedeb:	e8 e4 b2 89 00       	call   f5a0d4 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x120>
  6bedf0:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bedf7:	48 89 82 00 01 00 00 	mov    QWORD PTR [rdx+0x100],rax
  6bedfe:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bee05:	48 8b 80 00 01 00 00 	mov    rax,QWORD PTR [rax+0x100]
  6bee0c:	48 85 c0             	test   rax,rax
  6bee0f:	75 1b                	jne    6bee2c <_ZN13KSkillManagerD1Ev@@Base+0xb30>
  6bee11:	48 8d 3d 90 2f d0 00 	lea    rdi,[rip+0xd02f90]        # 13c1da8 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x148>
  6bee18:	b8 00 00 00 00       	mov    eax,0x0
  6bee1d:	e8 46 c0 d8 ff       	call   44ae68 <printf@plt>
  6bee22:	bb 00 00 00 00       	mov    ebx,0x0
  6bee27:	e9 01 13 00 00       	jmp    6c012d <_ZN13KSkillManagerD1Ev@@Base+0x1e31>
  6bee2c:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bee33:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bee3a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bee3d:	48 83 c0 28          	add    rax,0x28
  6bee41:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bee44:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bee4b:	48 8b 92 f0 00 00 00 	mov    rdx,QWORD PTR [rdx+0xf0]
  6bee52:	48 89 d7             	mov    rdi,rdx
  6bee55:	ff d0                	call   rax
  6bee57:	8d 50 ff             	lea    edx,[rax-0x1]
  6bee5a:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bee61:	89 90 b8 03 00 00    	mov    DWORD PTR [rax+0x3b8],edx
  6bee67:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bee6e:	8b 80 b8 03 00 00    	mov    eax,DWORD PTR [rax+0x3b8]
  6bee74:	85 c0                	test   eax,eax
  6bee76:	7f 0a                	jg     6bee82 <_ZN13KSkillManagerD1Ev@@Base+0xb86>
  6bee78:	bb 01 00 00 00       	mov    ebx,0x1
  6bee7d:	e9 ab 12 00 00       	jmp    6c012d <_ZN13KSkillManagerD1Ev@@Base+0x1e31>
  6bee82:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bee89:	8b 80 b8 03 00 00    	mov    eax,DWORD PTR [rax+0x3b8]
  6bee8f:	83 c0 01             	add    eax,0x1
  6bee92:	48 63 d8             	movsxd rbx,eax
  6bee95:	48 89 d8             	mov    rax,rbx
  6bee98:	48 c1 e0 03          	shl    rax,0x3
  6bee9c:	48 01 d8             	add    rax,rbx
  6bee9f:	48 01 c0             	add    rax,rax
  6beea2:	48 01 d8             	add    rax,rbx
  6beea5:	48 c1 e0 02          	shl    rax,0x2
  6beea9:	48 89 c7             	mov    rdi,rax
  6beeac:	e8 4f 61 c9 00       	call   1355000 <_Znam@@Base>
  6beeb1:	49 89 c5             	mov    r13,rax
  6beeb4:	4c 89 e8             	mov    rax,r13
  6beeb7:	49 89 c4             	mov    r12,rax
  6beeba:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  6beebe:	48 89 c3             	mov    rbx,rax
  6beec1:	eb 10                	jmp    6beed3 <_ZN13KSkillManagerD1Ev@@Base+0xbd7>
  6beec3:	4c 89 e7             	mov    rdi,r12
  6beec6:	e8 eb b5 00 00       	call   6ca4b6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1ac>
  6beecb:	49 83 c4 4c          	add    r12,0x4c
  6beecf:	48 83 eb 01          	sub    rbx,0x1
  6beed3:	48 83 fb ff          	cmp    rbx,0xffffffffffffffff
  6beed7:	0f 95 c0             	setne  al
  6beeda:	84 c0                	test   al,al
  6beedc:	75 e5                	jne    6beec3 <_ZN13KSkillManagerD1Ev@@Base+0xbc7>
  6beede:	4c 89 ea             	mov    rdx,r13
  6beee1:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6beee8:	48 89 90 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],rdx
  6beeef:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6beef6:	8b 80 b8 03 00 00    	mov    eax,DWORD PTR [rax+0x3b8]
  6beefc:	83 c0 01             	add    eax,0x1
  6beeff:	48 98                	cdqe
  6bef01:	48 c1 e0 03          	shl    rax,0x3
  6bef05:	48 89 c7             	mov    rdi,rax
  6bef08:	e8 f3 60 c9 00       	call   1355000 <_Znam@@Base>
  6bef0d:	48 89 c2             	mov    rdx,rax
  6bef10:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bef17:	48 89 90 d0 00 00 00 	mov    QWORD PTR [rax+0xd0],rdx
  6bef1e:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bef25:	8b 80 b8 03 00 00    	mov    eax,DWORD PTR [rax+0x3b8]
  6bef2b:	83 c0 01             	add    eax,0x1
  6bef2e:	48 98                	cdqe
  6bef30:	48 8d 14 c5 00 00 00 	lea    rdx,[rax*8+0x0]
  6bef37:	00 
  6bef38:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bef3f:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  6bef46:	be 00 00 00 00       	mov    esi,0x0
  6bef4b:	48 89 c7             	mov    rdi,rax
  6bef4e:	e8 15 c3 d8 ff       	call   44b268 <memset@plt>
  6bef53:	c7 45 bc 02 00 00 00 	mov    DWORD PTR [rbp-0x44],0x2
  6bef5a:	e9 e1 0b 00 00       	jmp    6bfb40 <_ZN13KSkillManagerD1Ev@@Base+0x1844>
  6bef5f:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bef66:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bef6d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bef70:	48 83 c0 48          	add    rax,0x48
  6bef74:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bef77:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bef7e:	48 8b 9a f0 00 00 00 	mov    rbx,QWORD PTR [rdx+0xf0]
  6bef85:	48 8d 95 6c ff ff ff 	lea    rdx,[rbp-0x94]
  6bef8c:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  6bef8f:	41 b9 01 00 00 00    	mov    r9d,0x1
  6bef95:	49 89 d0             	mov    r8,rdx
  6bef98:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  6bef9d:	48 8d 15 34 2e d0 00 	lea    rdx,[rip+0xd02e34]        # 13c1dd8 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x178>
  6befa4:	48 89 df             	mov    rdi,rbx
  6befa7:	ff d0                	call   rax
  6befa9:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6befb0:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6befb7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6befba:	48 83 c0 48          	add    rax,0x48
  6befbe:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6befc1:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6befc8:	48 8b 9a f0 00 00 00 	mov    rbx,QWORD PTR [rdx+0xf0]
  6befcf:	48 8d 95 68 ff ff ff 	lea    rdx,[rbp-0x98]
  6befd6:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  6befd9:	41 b9 01 00 00 00    	mov    r9d,0x1
  6befdf:	49 89 d0             	mov    r8,rdx
  6befe2:	b9 fe ff ff ff       	mov    ecx,0xfffffffe
  6befe7:	48 8d 15 ed 2d d0 00 	lea    rdx,[rip+0xd02ded]        # 13c1ddb <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x17b>
  6befee:	48 89 df             	mov    rdi,rbx
  6beff1:	ff d0                	call   rax
  6beff3:	8b 8d 68 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x98]
  6beff9:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  6beffe:	89 c8                	mov    eax,ecx
  6bf000:	f7 ea                	imul   edx
  6bf002:	c1 fa 05             	sar    edx,0x5
  6bf005:	89 c8                	mov    eax,ecx
  6bf007:	c1 f8 1f             	sar    eax,0x1f
  6bf00a:	89 d3                	mov    ebx,edx
  6bf00c:	29 c3                	sub    ebx,eax
  6bf00e:	89 d8                	mov    eax,ebx
  6bf010:	6b c0 64             	imul   eax,eax,0x64
  6bf013:	89 ca                	mov    edx,ecx
  6bf015:	29 c2                	sub    edx,eax
  6bf017:	89 d0                	mov    eax,edx
  6bf019:	89 85 68 ff ff ff    	mov    DWORD PTR [rbp-0x98],eax
  6bf01f:	8b 85 6c ff ff ff    	mov    eax,DWORD PTR [rbp-0x94]
  6bf025:	85 c0                	test   eax,eax
  6bf027:	7e 23                	jle    6bf04c <_ZN13KSkillManagerD1Ev@@Base+0xd50>
  6bf029:	8b 85 6c ff ff ff    	mov    eax,DWORD PTR [rbp-0x94]
  6bf02f:	3d ff ff 00 00       	cmp    eax,0xffff
  6bf034:	7f 16                	jg     6bf04c <_ZN13KSkillManagerD1Ev@@Base+0xd50>
  6bf036:	8b 85 68 ff ff ff    	mov    eax,DWORD PTR [rbp-0x98]
  6bf03c:	83 f8 ff             	cmp    eax,0xffffffff
  6bf03f:	7c 0b                	jl     6bf04c <_ZN13KSkillManagerD1Ev@@Base+0xd50>
  6bf041:	8b 85 68 ff ff ff    	mov    eax,DWORD PTR [rbp-0x98]
  6bf047:	83 f8 32             	cmp    eax,0x32
  6bf04a:	7e 7f                	jle    6bf0cb <_ZN13KSkillManagerD1Ev@@Base+0xdcf>
  6bf04c:	48 8b 05 6d e1 7c 01 	mov    rax,QWORD PTR [rip+0x17ce16d]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  6bf053:	48 8d 90 00 54 03 00 	lea    rdx,[rax+0x35400]
  6bf05a:	48 8d 85 90 fe ff ff 	lea    rax,[rbp-0x170]
  6bf061:	48 89 d1             	mov    rcx,rdx
  6bf064:	48 8d 15 75 2d d0 00 	lea    rdx,[rip+0xd02d75]        # 13c1de0 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x180>
  6bf06b:	be 80 00 00 00       	mov    esi,0x80
  6bf070:	48 89 c7             	mov    rdi,rax
  6bf073:	b8 00 00 00 00       	mov    eax,0x0
  6bf078:	e8 0b c5 d8 ff       	call   44b588 <snprintf@plt>
  6bf07d:	c6 85 0f ff ff ff 00 	mov    BYTE PTR [rbp-0xf1],0x0
  6bf084:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  6bf08a:	48 8d 85 90 fe ff ff 	lea    rax,[rbp-0x170]
  6bf091:	48 89 c6             	mov    rsi,rax
  6bf094:	bf 03 00 00 00       	mov    edi,0x3
  6bf099:	b8 00 00 00 00       	mov    eax,0x0
  6bf09e:	e8 f9 11 8a 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6bf0a3:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  6bf0a9:	48 8b 05 10 e1 7c 01 	mov    rax,QWORD PTR [rip+0x17ce110]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  6bf0b0:	48 8d 80 00 54 03 00 	lea    rax,[rax+0x35400]
  6bf0b7:	89 d6                	mov    esi,edx
  6bf0b9:	48 89 c7             	mov    rdi,rax
  6bf0bc:	b8 00 00 00 00       	mov    eax,0x0
  6bf0c1:	e8 a2 bd d8 ff       	call   44ae68 <printf@plt>
  6bf0c6:	e9 71 0a 00 00       	jmp    6bfb3c <_ZN13KSkillManagerD1Ev@@Base+0x1840>
  6bf0cb:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf0d2:	48 8b 88 c8 00 00 00 	mov    rcx,QWORD PTR [rax+0xc8]
  6bf0d9:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf0e0:	8b 80 c8 03 00 00    	mov    eax,DWORD PTR [rax+0x3c8]
  6bf0e6:	48 98                	cdqe
  6bf0e8:	48 8d 50 01          	lea    rdx,[rax+0x1]
  6bf0ec:	48 89 d0             	mov    rax,rdx
  6bf0ef:	48 c1 e0 03          	shl    rax,0x3
  6bf0f3:	48 01 d0             	add    rax,rdx
  6bf0f6:	48 01 c0             	add    rax,rax
  6bf0f9:	48 01 d0             	add    rax,rdx
  6bf0fc:	48 c1 e0 02          	shl    rax,0x2
  6bf100:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6bf104:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  6bf108:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6bf10c:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  6bf10f:	89 10                	mov    DWORD PTR [rax],edx
  6bf111:	8b 95 68 ff ff ff    	mov    edx,DWORD PTR [rbp-0x98]
  6bf117:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6bf11b:	89 50 24             	mov    DWORD PTR [rax+0x24],edx
  6bf11e:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf125:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bf12c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf12f:	48 83 c0 30          	add    rax,0x30
  6bf133:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf136:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  6bf13a:	48 8d 4a 04          	lea    rcx,[rdx+0x4]
  6bf13e:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bf145:	48 8b 9a f0 00 00 00 	mov    rbx,QWORD PTR [rdx+0xf0]
  6bf14c:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  6bf14f:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  6bf156:	41 b9 20 00 00 00    	mov    r9d,0x20
  6bf15c:	49 89 c8             	mov    r8,rcx
  6bf15f:	48 8d 0d 8d 2c d0 00 	lea    rcx,[rip+0xd02c8d]        # 13c1df3 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x193>
  6bf166:	48 8d 15 87 2c d0 00 	lea    rdx,[rip+0xd02c87]        # 13c1df4 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x194>
  6bf16d:	48 89 df             	mov    rdi,rbx
  6bf170:	ff d0                	call   rax
  6bf172:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  6bf176:	48 89 c7             	mov    rdi,rax
  6bf179:	e8 ea cc d8 ff       	call   44be68 <_ZNSaIcEC1Ev@plt>
  6bf17e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6bf182:	48 8d 48 04          	lea    rcx,[rax+0x4]
  6bf186:	48 8d 55 8f          	lea    rdx,[rbp-0x71]
  6bf18a:	48 8d 45 80          	lea    rax,[rbp-0x80]
  6bf18e:	48 89 ce             	mov    rsi,rcx
  6bf191:	48 89 c7             	mov    rdi,rax
  6bf194:	e8 2f d0 d8 ff       	call   44c1c8 <_ZNSsC1EPKcRKSaIcE@plt>
  6bf199:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf1a0:	48 8d 90 38 01 00 00 	lea    rdx,[rax+0x138]
  6bf1a7:	48 8d 45 80          	lea    rax,[rbp-0x80]
  6bf1ab:	48 89 c6             	mov    rsi,rax
  6bf1ae:	48 89 d7             	mov    rdi,rdx
  6bf1b1:	e8 88 b7 00 00       	call   6ca93e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x634>
  6bf1b6:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  6bf1bc:	89 10                	mov    DWORD PTR [rax],edx
  6bf1be:	48 8d 45 80          	lea    rax,[rbp-0x80]
  6bf1c2:	48 89 c7             	mov    rdi,rax
  6bf1c5:	e8 de cf d8 ff       	call   44c1a8 <_ZNSsD1Ev@plt>
  6bf1ca:	eb 38                	jmp    6bf204 <_ZN13KSkillManagerD1Ev@@Base+0xf08>
  6bf1cc:	89 d3                	mov    ebx,edx
  6bf1ce:	49 89 c4             	mov    r12,rax
  6bf1d1:	48 8d 45 80          	lea    rax,[rbp-0x80]
  6bf1d5:	48 89 c7             	mov    rdi,rax
  6bf1d8:	e8 cb cf d8 ff       	call   44c1a8 <_ZNSsD1Ev@plt>
  6bf1dd:	4c 89 e0             	mov    rax,r12
  6bf1e0:	48 63 d3             	movsxd rdx,ebx
  6bf1e3:	eb 00                	jmp    6bf1e5 <_ZN13KSkillManagerD1Ev@@Base+0xee9>
  6bf1e5:	89 d3                	mov    ebx,edx
  6bf1e7:	49 89 c4             	mov    r12,rax
  6bf1ea:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  6bf1ee:	48 89 c7             	mov    rdi,rax
  6bf1f1:	e8 e2 d0 d8 ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  6bf1f6:	4c 89 e0             	mov    rax,r12
  6bf1f9:	48 63 d3             	movsxd rdx,ebx
  6bf1fc:	48 89 c7             	mov    rdi,rax
  6bf1ff:	e8 24 c6 d8 ff       	call   44b828 <_Unwind_Resume@plt>
  6bf204:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  6bf208:	48 89 c7             	mov    rdi,rax
  6bf20b:	e8 c8 d0 d8 ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  6bf210:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf217:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bf21e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf221:	48 83 c0 48          	add    rax,0x48
  6bf225:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf228:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  6bf22c:	48 8d 4a 2c          	lea    rcx,[rdx+0x2c]
  6bf230:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bf237:	48 8b 9a f0 00 00 00 	mov    rbx,QWORD PTR [rdx+0xf0]
  6bf23e:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  6bf241:	41 b9 01 00 00 00    	mov    r9d,0x1
  6bf247:	49 89 c8             	mov    r8,rcx
  6bf24a:	b9 14 00 00 00       	mov    ecx,0x14
  6bf24f:	48 8d 15 a3 2b d0 00 	lea    rdx,[rip+0xd02ba3]        # 13c1df9 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x199>
  6bf256:	48 89 df             	mov    rdi,rbx
  6bf259:	ff d0                	call   rax
  6bf25b:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf262:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bf269:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf26c:	48 83 c0 48          	add    rax,0x48
  6bf270:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf273:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  6bf277:	48 8d 7a 30          	lea    rdi,[rdx+0x30]
  6bf27b:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  6bf27f:	8b 52 2c             	mov    edx,DWORD PTR [rdx+0x2c]
  6bf282:	48 8b 8d 88 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x178]
  6bf289:	48 8b 99 f0 00 00 00 	mov    rbx,QWORD PTR [rcx+0xf0]
  6bf290:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  6bf293:	41 b9 01 00 00 00    	mov    r9d,0x1
  6bf299:	49 89 f8             	mov    r8,rdi
  6bf29c:	89 d1                	mov    ecx,edx
  6bf29e:	48 8d 15 5d 2b d0 00 	lea    rdx,[rip+0xd02b5d]        # 13c1e02 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x1a2>
  6bf2a5:	48 89 df             	mov    rdi,rbx
  6bf2a8:	ff d0                	call   rax
  6bf2aa:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf2b1:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bf2b8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf2bb:	48 83 c0 48          	add    rax,0x48
  6bf2bf:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf2c2:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  6bf2c6:	48 8d 7a 34          	lea    rdi,[rdx+0x34]
  6bf2ca:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  6bf2ce:	8b 52 2c             	mov    edx,DWORD PTR [rdx+0x2c]
  6bf2d1:	48 8b 8d 88 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x178]
  6bf2d8:	48 8b 99 f0 00 00 00 	mov    rbx,QWORD PTR [rcx+0xf0]
  6bf2df:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  6bf2e2:	41 b9 01 00 00 00    	mov    r9d,0x1
  6bf2e8:	49 89 f8             	mov    r8,rdi
  6bf2eb:	89 d1                	mov    ecx,edx
  6bf2ed:	48 8d 15 1d 2b d0 00 	lea    rdx,[rip+0xd02b1d]        # 13c1e11 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x1b1>
  6bf2f4:	48 89 df             	mov    rdi,rbx
  6bf2f7:	ff d0                	call   rax
  6bf2f9:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  6bf300:	e9 80 00 00 00       	jmp    6bf385 <_ZN13KSkillManagerD1Ev@@Base+0x1089>
  6bf305:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6bf308:	8d 50 01             	lea    edx,[rax+0x1]
  6bf30b:	48 8d 85 90 fe ff ff 	lea    rax,[rbp-0x170]
  6bf312:	48 8d 35 0d 2b d0 00 	lea    rsi,[rip+0xd02b0d]        # 13c1e26 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x1c6>
  6bf319:	48 89 c7             	mov    rdi,rax
  6bf31c:	b8 00 00 00 00       	mov    eax,0x0
  6bf321:	e8 92 cc d8 ff       	call   44bfb8 <sprintf@plt>
  6bf326:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf32d:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bf334:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf337:	48 83 c0 48          	add    rax,0x48
  6bf33b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf33e:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6bf341:	48 63 d2             	movsxd rdx,edx
  6bf344:	48 83 c2 0c          	add    rdx,0xc
  6bf348:	48 c1 e2 02          	shl    rdx,0x2
  6bf34c:	48 03 55 c0          	add    rdx,QWORD PTR [rbp-0x40]
  6bf350:	48 8d 7a 08          	lea    rdi,[rdx+0x8]
  6bf354:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  6bf358:	8b 4a 34             	mov    ecx,DWORD PTR [rdx+0x34]
  6bf35b:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bf362:	48 8b 9a f0 00 00 00 	mov    rbx,QWORD PTR [rdx+0xf0]
  6bf369:	48 8d 95 90 fe ff ff 	lea    rdx,[rbp-0x170]
  6bf370:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  6bf373:	41 b9 01 00 00 00    	mov    r9d,0x1
  6bf379:	49 89 f8             	mov    r8,rdi
  6bf37c:	48 89 df             	mov    rdi,rbx
  6bf37f:	ff d0                	call   rax
  6bf381:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  6bf385:	83 7d cc 04          	cmp    DWORD PTR [rbp-0x34],0x4
  6bf389:	0f 9e c0             	setle  al
  6bf38c:	84 c0                	test   al,al
  6bf38e:	0f 85 71 ff ff ff    	jne    6bf305 <_ZN13KSkillManagerD1Ev@@Base+0x1009>
  6bf394:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6bf398:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6bf39b:	83 f8 ff             	cmp    eax,0xffffffff
  6bf39e:	0f 85 08 01 00 00    	jne    6bf4ac <_ZN13KSkillManagerD1Ev@@Base+0x11b0>
  6bf3a4:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6bf3a8:	c7 40 24 00 00 00 00 	mov    DWORD PTR [rax+0x24],0x0
  6bf3af:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf3b6:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bf3bd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf3c0:	48 83 c0 48          	add    rax,0x48
  6bf3c4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf3c7:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bf3ce:	48 8b 9a f0 00 00 00 	mov    rbx,QWORD PTR [rdx+0xf0]
  6bf3d5:	48 8d 95 50 ff ff ff 	lea    rdx,[rbp-0xb0]
  6bf3dc:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  6bf3df:	41 b9 01 00 00 00    	mov    r9d,0x1
  6bf3e5:	49 89 d0             	mov    r8,rdx
  6bf3e8:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  6bf3ed:	48 8d 15 45 2a d0 00 	lea    rdx,[rip+0xd02a45]        # 13c1e39 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x1d9>
  6bf3f4:	48 89 df             	mov    rdi,rbx
  6bf3f7:	ff d0                	call   rax
  6bf3f9:	8b 85 50 ff ff ff    	mov    eax,DWORD PTR [rbp-0xb0]
  6bf3ff:	85 c0                	test   eax,eax
  6bf401:	0f 88 a5 00 00 00    	js     6bf4ac <_ZN13KSkillManagerD1Ev@@Base+0x11b0>
  6bf407:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  6bf40e:	e9 8a 00 00 00       	jmp    6bf49d <_ZN13KSkillManagerD1Ev@@Base+0x11a1>
  6bf413:	8b 95 50 ff ff ff    	mov    edx,DWORD PTR [rbp-0xb0]
  6bf419:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6bf41c:	89 d3                	mov    ebx,edx
  6bf41e:	89 c1                	mov    ecx,eax
  6bf420:	d3 fb                	sar    ebx,cl
  6bf422:	89 d8                	mov    eax,ebx
  6bf424:	83 e0 01             	and    eax,0x1
  6bf427:	84 c0                	test   al,al
  6bf429:	74 6e                	je     6bf499 <_ZN13KSkillManagerD1Ev@@Base+0x119d>
  6bf42b:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  6bf432:	eb 5a                	jmp    6bf48e <_ZN13KSkillManagerD1Ev@@Base+0x1192>
  6bf434:	8b 4d d0             	mov    ecx,DWORD PTR [rbp-0x30]
  6bf437:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6bf43a:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf441:	48 63 d2             	movsxd rdx,edx
  6bf444:	48 63 c9             	movsxd rcx,ecx
  6bf447:	48 01 c9             	add    rcx,rcx
  6bf44a:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6bf44e:	48 81 c2 cc 00 00 00 	add    rdx,0xcc
  6bf455:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6bf459:	85 c0                	test   eax,eax
  6bf45b:	75 2d                	jne    6bf48a <_ZN13KSkillManagerD1Ev@@Base+0x118e>
  6bf45d:	8b 5d d0             	mov    ebx,DWORD PTR [rbp-0x30]
  6bf460:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  6bf463:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  6bf469:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf470:	48 63 c9             	movsxd rcx,ecx
  6bf473:	48 63 db             	movsxd rbx,ebx
  6bf476:	48 01 db             	add    rbx,rbx
  6bf479:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6bf47d:	48 81 c1 cc 00 00 00 	add    rcx,0xcc
  6bf484:	89 54 88 08          	mov    DWORD PTR [rax+rcx*4+0x8],edx
  6bf488:	eb 0f                	jmp    6bf499 <_ZN13KSkillManagerD1Ev@@Base+0x119d>
  6bf48a:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  6bf48e:	83 7d d4 01          	cmp    DWORD PTR [rbp-0x2c],0x1
  6bf492:	0f 9e c0             	setle  al
  6bf495:	84 c0                	test   al,al
  6bf497:	75 9b                	jne    6bf434 <_ZN13KSkillManagerD1Ev@@Base+0x1138>
  6bf499:	83 45 d0 01          	add    DWORD PTR [rbp-0x30],0x1
  6bf49d:	83 7d d0 0f          	cmp    DWORD PTR [rbp-0x30],0xf
  6bf4a1:	0f 9e c0             	setle  al
  6bf4a4:	84 c0                	test   al,al
  6bf4a6:	0f 85 67 ff ff ff    	jne    6bf413 <_ZN13KSkillManagerD1Ev@@Base+0x1117>
  6bf4ac:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf4b3:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  6bf4ba:	48 8d 85 6c ff ff ff 	lea    rax,[rbp-0x94]
  6bf4c1:	48 89 c6             	mov    rsi,rax
  6bf4c4:	48 89 d7             	mov    rdi,rdx
  6bf4c7:	e8 08 b7 00 00       	call   6cabd4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x8ca>
  6bf4cc:	48 85 c0             	test   rax,rax
  6bf4cf:	0f 94 c0             	sete   al
  6bf4d2:	84 c0                	test   al,al
  6bf4d4:	74 28                	je     6bf4fe <_ZN13KSkillManagerD1Ev@@Base+0x1202>
  6bf4d6:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf4dd:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  6bf4e4:	48 8d 85 6c ff ff ff 	lea    rax,[rbp-0x94]
  6bf4eb:	48 89 c6             	mov    rsi,rax
  6bf4ee:	48 89 d7             	mov    rdi,rdx
  6bf4f1:	e8 7a 42 e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bf4f6:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  6bf4fc:	89 10                	mov    DWORD PTR [rax],edx
  6bf4fe:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf505:	48 8d 90 68 01 00 00 	lea    rdx,[rax+0x168]
  6bf50c:	48 8d 85 6c ff ff ff 	lea    rax,[rbp-0x94]
  6bf513:	48 89 c6             	mov    rsi,rax
  6bf516:	48 89 d7             	mov    rdi,rdx
  6bf519:	e8 b6 b6 00 00       	call   6cabd4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x8ca>
  6bf51e:	48 85 c0             	test   rax,rax
  6bf521:	0f 94 c0             	sete   al
  6bf524:	84 c0                	test   al,al
  6bf526:	74 28                	je     6bf550 <_ZN13KSkillManagerD1Ev@@Base+0x1254>
  6bf528:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf52f:	48 8d 90 68 01 00 00 	lea    rdx,[rax+0x168]
  6bf536:	48 8d 85 6c ff ff ff 	lea    rax,[rbp-0x94]
  6bf53d:	48 89 c6             	mov    rsi,rax
  6bf540:	48 89 d7             	mov    rdi,rdx
  6bf543:	e8 28 42 e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bf548:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  6bf54e:	89 10                	mov    DWORD PTR [rax],edx
  6bf550:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf557:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bf55e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf561:	48 83 c0 48          	add    rax,0x48
  6bf565:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf568:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bf56f:	48 8b 9a f0 00 00 00 	mov    rbx,QWORD PTR [rdx+0xf0]
  6bf576:	48 8d 95 64 ff ff ff 	lea    rdx,[rbp-0x9c]
  6bf57d:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  6bf580:	41 b9 01 00 00 00    	mov    r9d,0x1
  6bf586:	49 89 d0             	mov    r8,rdx
  6bf589:	b9 00 00 00 00       	mov    ecx,0x0
  6bf58e:	48 8d 15 b0 28 d0 00 	lea    rdx,[rip+0xd028b0]        # 13c1e45 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x1e5>
  6bf595:	48 89 df             	mov    rdi,rbx
  6bf598:	ff d0                	call   rax
  6bf59a:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf5a1:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bf5a8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf5ab:	48 83 c0 48          	add    rax,0x48
  6bf5af:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf5b2:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bf5b9:	48 8b 9a f0 00 00 00 	mov    rbx,QWORD PTR [rdx+0xf0]
  6bf5c0:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  6bf5c7:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  6bf5ca:	41 b9 01 00 00 00    	mov    r9d,0x1
  6bf5d0:	49 89 d0             	mov    r8,rdx
  6bf5d3:	b9 00 00 00 00       	mov    ecx,0x0
  6bf5d8:	48 8d 15 72 28 d0 00 	lea    rdx,[rip+0xd02872]        # 13c1e51 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x1f1>
  6bf5df:	48 89 df             	mov    rdi,rbx
  6bf5e2:	ff d0                	call   rax
  6bf5e4:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf5eb:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bf5f2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf5f5:	48 83 c0 48          	add    rax,0x48
  6bf5f9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf5fc:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bf603:	48 8b 9a f0 00 00 00 	mov    rbx,QWORD PTR [rdx+0xf0]
  6bf60a:	48 8d 95 5c ff ff ff 	lea    rdx,[rbp-0xa4]
  6bf611:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  6bf614:	41 b9 01 00 00 00    	mov    r9d,0x1
  6bf61a:	49 89 d0             	mov    r8,rdx
  6bf61d:	b9 00 00 00 00       	mov    ecx,0x0
  6bf622:	48 8d 15 34 28 d0 00 	lea    rdx,[rip+0xd02834]        # 13c1e5d <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x1fd>
  6bf629:	48 89 df             	mov    rdi,rbx
  6bf62c:	ff d0                	call   rax
  6bf62e:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf635:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bf63c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf63f:	48 83 c0 48          	add    rax,0x48
  6bf643:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bf646:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bf64d:	48 8b 9a f0 00 00 00 	mov    rbx,QWORD PTR [rdx+0xf0]
  6bf654:	48 8d 95 58 ff ff ff 	lea    rdx,[rbp-0xa8]
  6bf65b:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  6bf65e:	41 b9 01 00 00 00    	mov    r9d,0x1
  6bf664:	49 89 d0             	mov    r8,rdx
  6bf667:	b9 00 00 00 00       	mov    ecx,0x0
  6bf66c:	48 8d 15 f6 27 d0 00 	lea    rdx,[rip+0xd027f6]        # 13c1e69 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x209>
  6bf673:	48 89 df             	mov    rdi,rbx
  6bf676:	ff d0                	call   rax
  6bf678:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  6bf67e:	85 c0                	test   eax,eax
  6bf680:	0f 84 12 01 00 00    	je     6bf798 <_ZN13KSkillManagerD1Ev@@Base+0x149c>
  6bf686:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf68d:	48 8d 90 68 01 00 00 	lea    rdx,[rax+0x168]
  6bf694:	48 8d 85 64 ff ff ff 	lea    rax,[rbp-0x9c]
  6bf69b:	48 89 c6             	mov    rsi,rax
  6bf69e:	48 89 d7             	mov    rdi,rdx
  6bf6a1:	e8 2e b5 00 00       	call   6cabd4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x8ca>
  6bf6a6:	48 85 c0             	test   rax,rax
  6bf6a9:	74 2c                	je     6bf6d7 <_ZN13KSkillManagerD1Ev@@Base+0x13db>
  6bf6ab:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf6b2:	48 8d 90 68 01 00 00 	lea    rdx,[rax+0x168]
  6bf6b9:	48 8d 85 64 ff ff ff 	lea    rax,[rbp-0x9c]
  6bf6c0:	48 89 c6             	mov    rsi,rax
  6bf6c3:	48 89 d7             	mov    rdi,rdx
  6bf6c6:	e8 a5 40 e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bf6cb:	8b 10                	mov    edx,DWORD PTR [rax]
  6bf6cd:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  6bf6d3:	39 c2                	cmp    edx,eax
  6bf6d5:	75 07                	jne    6bf6de <_ZN13KSkillManagerD1Ev@@Base+0x13e2>
  6bf6d7:	b8 01 00 00 00       	mov    eax,0x1
  6bf6dc:	eb 05                	jmp    6bf6e3 <_ZN13KSkillManagerD1Ev@@Base+0x13e7>
  6bf6de:	b8 00 00 00 00       	mov    eax,0x0
  6bf6e3:	84 c0                	test   al,al
  6bf6e5:	74 28                	je     6bf70f <_ZN13KSkillManagerD1Ev@@Base+0x1413>
  6bf6e7:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf6ee:	48 8d 90 68 01 00 00 	lea    rdx,[rax+0x168]
  6bf6f5:	48 8d 85 64 ff ff ff 	lea    rax,[rbp-0x9c]
  6bf6fc:	48 89 c6             	mov    rsi,rax
  6bf6ff:	48 89 d7             	mov    rdi,rdx
  6bf702:	e8 69 40 e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bf707:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  6bf70d:	89 10                	mov    DWORD PTR [rax],edx
  6bf70f:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf716:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  6bf71d:	48 8d 85 64 ff ff ff 	lea    rax,[rbp-0x9c]
  6bf724:	48 89 c6             	mov    rsi,rax
  6bf727:	48 89 d7             	mov    rdi,rdx
  6bf72a:	e8 a5 b4 00 00       	call   6cabd4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x8ca>
  6bf72f:	48 85 c0             	test   rax,rax
  6bf732:	74 2c                	je     6bf760 <_ZN13KSkillManagerD1Ev@@Base+0x1464>
  6bf734:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf73b:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  6bf742:	48 8d 85 64 ff ff ff 	lea    rax,[rbp-0x9c]
  6bf749:	48 89 c6             	mov    rsi,rax
  6bf74c:	48 89 d7             	mov    rdi,rdx
  6bf74f:	e8 1c 40 e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bf754:	8b 10                	mov    edx,DWORD PTR [rax]
  6bf756:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  6bf75c:	39 c2                	cmp    edx,eax
  6bf75e:	75 07                	jne    6bf767 <_ZN13KSkillManagerD1Ev@@Base+0x146b>
  6bf760:	b8 01 00 00 00       	mov    eax,0x1
  6bf765:	eb 05                	jmp    6bf76c <_ZN13KSkillManagerD1Ev@@Base+0x1470>
  6bf767:	b8 00 00 00 00       	mov    eax,0x0
  6bf76c:	84 c0                	test   al,al
  6bf76e:	74 28                	je     6bf798 <_ZN13KSkillManagerD1Ev@@Base+0x149c>
  6bf770:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf777:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  6bf77e:	48 8d 85 64 ff ff ff 	lea    rax,[rbp-0x9c]
  6bf785:	48 89 c6             	mov    rsi,rax
  6bf788:	48 89 d7             	mov    rdi,rdx
  6bf78b:	e8 e0 3f e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bf790:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  6bf796:	89 10                	mov    DWORD PTR [rax],edx
  6bf798:	8b 85 60 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa0]
  6bf79e:	85 c0                	test   eax,eax
  6bf7a0:	0f 84 12 01 00 00    	je     6bf8b8 <_ZN13KSkillManagerD1Ev@@Base+0x15bc>
  6bf7a6:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf7ad:	48 8d 90 68 01 00 00 	lea    rdx,[rax+0x168]
  6bf7b4:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6bf7bb:	48 89 c6             	mov    rsi,rax
  6bf7be:	48 89 d7             	mov    rdi,rdx
  6bf7c1:	e8 0e b4 00 00       	call   6cabd4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x8ca>
  6bf7c6:	48 85 c0             	test   rax,rax
  6bf7c9:	74 2c                	je     6bf7f7 <_ZN13KSkillManagerD1Ev@@Base+0x14fb>
  6bf7cb:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf7d2:	48 8d 90 68 01 00 00 	lea    rdx,[rax+0x168]
  6bf7d9:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6bf7e0:	48 89 c6             	mov    rsi,rax
  6bf7e3:	48 89 d7             	mov    rdi,rdx
  6bf7e6:	e8 85 3f e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bf7eb:	8b 10                	mov    edx,DWORD PTR [rax]
  6bf7ed:	8b 85 60 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa0]
  6bf7f3:	39 c2                	cmp    edx,eax
  6bf7f5:	75 07                	jne    6bf7fe <_ZN13KSkillManagerD1Ev@@Base+0x1502>
  6bf7f7:	b8 01 00 00 00       	mov    eax,0x1
  6bf7fc:	eb 05                	jmp    6bf803 <_ZN13KSkillManagerD1Ev@@Base+0x1507>
  6bf7fe:	b8 00 00 00 00       	mov    eax,0x0
  6bf803:	84 c0                	test   al,al
  6bf805:	74 28                	je     6bf82f <_ZN13KSkillManagerD1Ev@@Base+0x1533>
  6bf807:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf80e:	48 8d 90 68 01 00 00 	lea    rdx,[rax+0x168]
  6bf815:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6bf81c:	48 89 c6             	mov    rsi,rax
  6bf81f:	48 89 d7             	mov    rdi,rdx
  6bf822:	e8 49 3f e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bf827:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  6bf82d:	89 10                	mov    DWORD PTR [rax],edx
  6bf82f:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf836:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  6bf83d:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6bf844:	48 89 c6             	mov    rsi,rax
  6bf847:	48 89 d7             	mov    rdi,rdx
  6bf84a:	e8 85 b3 00 00       	call   6cabd4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x8ca>
  6bf84f:	48 85 c0             	test   rax,rax
  6bf852:	74 2c                	je     6bf880 <_ZN13KSkillManagerD1Ev@@Base+0x1584>
  6bf854:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf85b:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  6bf862:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6bf869:	48 89 c6             	mov    rsi,rax
  6bf86c:	48 89 d7             	mov    rdi,rdx
  6bf86f:	e8 fc 3e e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bf874:	8b 10                	mov    edx,DWORD PTR [rax]
  6bf876:	8b 85 60 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa0]
  6bf87c:	39 c2                	cmp    edx,eax
  6bf87e:	75 07                	jne    6bf887 <_ZN13KSkillManagerD1Ev@@Base+0x158b>
  6bf880:	b8 01 00 00 00       	mov    eax,0x1
  6bf885:	eb 05                	jmp    6bf88c <_ZN13KSkillManagerD1Ev@@Base+0x1590>
  6bf887:	b8 00 00 00 00       	mov    eax,0x0
  6bf88c:	84 c0                	test   al,al
  6bf88e:	74 28                	je     6bf8b8 <_ZN13KSkillManagerD1Ev@@Base+0x15bc>
  6bf890:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf897:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  6bf89e:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6bf8a5:	48 89 c6             	mov    rsi,rax
  6bf8a8:	48 89 d7             	mov    rdi,rdx
  6bf8ab:	e8 c0 3e e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bf8b0:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  6bf8b6:	89 10                	mov    DWORD PTR [rax],edx
  6bf8b8:	8b 85 5c ff ff ff    	mov    eax,DWORD PTR [rbp-0xa4]
  6bf8be:	85 c0                	test   eax,eax
  6bf8c0:	74 58                	je     6bf91a <_ZN13KSkillManagerD1Ev@@Base+0x161e>
  6bf8c2:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf8c9:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  6bf8d0:	48 8d 85 5c ff ff ff 	lea    rax,[rbp-0xa4]
  6bf8d7:	48 89 c6             	mov    rsi,rax
  6bf8da:	48 89 d7             	mov    rdi,rdx
  6bf8dd:	e8 f2 b2 00 00       	call   6cabd4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x8ca>
  6bf8e2:	48 85 c0             	test   rax,rax
  6bf8e5:	74 2c                	je     6bf913 <_ZN13KSkillManagerD1Ev@@Base+0x1617>
  6bf8e7:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf8ee:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  6bf8f5:	48 8d 85 5c ff ff ff 	lea    rax,[rbp-0xa4]
  6bf8fc:	48 89 c6             	mov    rsi,rax
  6bf8ff:	48 89 d7             	mov    rdi,rdx
  6bf902:	e8 69 3e e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bf907:	8b 10                	mov    edx,DWORD PTR [rax]
  6bf909:	8b 85 5c ff ff ff    	mov    eax,DWORD PTR [rbp-0xa4]
  6bf90f:	39 c2                	cmp    edx,eax
  6bf911:	75 07                	jne    6bf91a <_ZN13KSkillManagerD1Ev@@Base+0x161e>
  6bf913:	b8 01 00 00 00       	mov    eax,0x1
  6bf918:	eb 05                	jmp    6bf91f <_ZN13KSkillManagerD1Ev@@Base+0x1623>
  6bf91a:	b8 00 00 00 00       	mov    eax,0x0
  6bf91f:	84 c0                	test   al,al
  6bf921:	74 28                	je     6bf94b <_ZN13KSkillManagerD1Ev@@Base+0x164f>
  6bf923:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf92a:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  6bf931:	48 8d 85 5c ff ff ff 	lea    rax,[rbp-0xa4]
  6bf938:	48 89 c6             	mov    rsi,rax
  6bf93b:	48 89 d7             	mov    rdi,rdx
  6bf93e:	e8 2d 3e e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bf943:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  6bf949:	89 10                	mov    DWORD PTR [rax],edx
  6bf94b:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  6bf951:	85 c0                	test   eax,eax
  6bf953:	74 58                	je     6bf9ad <_ZN13KSkillManagerD1Ev@@Base+0x16b1>
  6bf955:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf95c:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  6bf963:	48 8d 85 58 ff ff ff 	lea    rax,[rbp-0xa8]
  6bf96a:	48 89 c6             	mov    rsi,rax
  6bf96d:	48 89 d7             	mov    rdi,rdx
  6bf970:	e8 5f b2 00 00       	call   6cabd4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x8ca>
  6bf975:	48 85 c0             	test   rax,rax
  6bf978:	74 2c                	je     6bf9a6 <_ZN13KSkillManagerD1Ev@@Base+0x16aa>
  6bf97a:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf981:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  6bf988:	48 8d 85 58 ff ff ff 	lea    rax,[rbp-0xa8]
  6bf98f:	48 89 c6             	mov    rsi,rax
  6bf992:	48 89 d7             	mov    rdi,rdx
  6bf995:	e8 d6 3d e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bf99a:	8b 10                	mov    edx,DWORD PTR [rax]
  6bf99c:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  6bf9a2:	39 c2                	cmp    edx,eax
  6bf9a4:	75 07                	jne    6bf9ad <_ZN13KSkillManagerD1Ev@@Base+0x16b1>
  6bf9a6:	b8 01 00 00 00       	mov    eax,0x1
  6bf9ab:	eb 05                	jmp    6bf9b2 <_ZN13KSkillManagerD1Ev@@Base+0x16b6>
  6bf9ad:	b8 00 00 00 00       	mov    eax,0x0
  6bf9b2:	84 c0                	test   al,al
  6bf9b4:	74 28                	je     6bf9de <_ZN13KSkillManagerD1Ev@@Base+0x16e2>
  6bf9b6:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf9bd:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  6bf9c4:	48 8d 85 58 ff ff ff 	lea    rax,[rbp-0xa8]
  6bf9cb:	48 89 c6             	mov    rsi,rax
  6bf9ce:	48 89 d7             	mov    rdi,rdx
  6bf9d1:	e8 9a 3d e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bf9d6:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  6bf9dc:	89 10                	mov    DWORD PTR [rax],edx
  6bf9de:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf9e5:	8b 80 c8 03 00 00    	mov    eax,DWORD PTR [rax+0x3c8]
  6bf9eb:	8d 50 01             	lea    edx,[rax+0x1]
  6bf9ee:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bf9f5:	89 90 c8 03 00 00    	mov    DWORD PTR [rax+0x3c8],edx
  6bf9fb:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bfa02:	48 8d 90 08 01 00 00 	lea    rdx,[rax+0x108]
  6bfa09:	48 8d 85 6c ff ff ff 	lea    rax,[rbp-0x94]
  6bfa10:	48 89 c6             	mov    rsi,rax
  6bfa13:	48 89 d7             	mov    rdi,rdx
  6bfa16:	e8 55 3d e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6bfa1b:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bfa22:	8b 92 c8 03 00 00    	mov    edx,DWORD PTR [rdx+0x3c8]
  6bfa28:	89 10                	mov    DWORD PTR [rax],edx
  6bfa2a:	c7 85 54 ff ff ff 00 	mov    DWORD PTR [rbp-0xac],0x0
  6bfa31:	00 00 00 
  6bfa34:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bfa3b:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bfa42:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bfa45:	48 83 c0 48          	add    rax,0x48
  6bfa49:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bfa4c:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bfa53:	48 8b 9a f0 00 00 00 	mov    rbx,QWORD PTR [rdx+0xf0]
  6bfa5a:	48 8d 95 54 ff ff ff 	lea    rdx,[rbp-0xac]
  6bfa61:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  6bfa64:	41 b9 01 00 00 00    	mov    r9d,0x1
  6bfa6a:	49 89 d0             	mov    r8,rdx
  6bfa6d:	b9 00 00 00 00       	mov    ecx,0x0
  6bfa72:	48 8d 15 01 24 d0 00 	lea    rdx,[rip+0xd02401]        # 13c1e7a <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x21a>
  6bfa79:	48 89 df             	mov    rdi,rbx
  6bfa7c:	ff d0                	call   rax
  6bfa7e:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bfa85:	48 8b 80 f0 00 00 00 	mov    rax,QWORD PTR [rax+0xf0]
  6bfa8c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bfa8f:	48 83 c0 48          	add    rax,0x48
  6bfa93:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6bfa96:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  6bfa9a:	48 8d 4a 28          	lea    rcx,[rdx+0x28]
  6bfa9e:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  6bfaa5:	48 8b 9a f0 00 00 00 	mov    rbx,QWORD PTR [rdx+0xf0]
  6bfaac:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  6bfaaf:	41 b9 01 00 00 00    	mov    r9d,0x1
  6bfab5:	49 89 c8             	mov    r8,rcx
  6bfab8:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  6bfabd:	48 8d 15 bc 23 d0 00 	lea    rdx,[rip+0xd023bc]        # 13c1e80 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x220>
  6bfac4:	48 89 df             	mov    rdi,rbx
  6bfac7:	ff d0                	call   rax
  6bfac9:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  6bfacf:	85 c0                	test   eax,eax
  6bfad1:	7e 5f                	jle    6bfb32 <_ZN13KSkillManagerD1Ev@@Base+0x1836>
  6bfad3:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  6bfad9:	83 f8 20             	cmp    eax,0x20
  6bfadc:	7f 57                	jg     6bfb35 <_ZN13KSkillManagerD1Ev@@Base+0x1839>
  6bfade:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6bfae2:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6bfae5:	85 c0                	test   eax,eax
  6bfae7:	78 4f                	js     6bfb38 <_ZN13KSkillManagerD1Ev@@Base+0x183c>
  6bfae9:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6bfaed:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6bfaf0:	83 f8 1d             	cmp    eax,0x1d
  6bfaf3:	7f 46                	jg     6bfb3b <_ZN13KSkillManagerD1Ev@@Base+0x183f>
  6bfaf5:	8b 95 54 ff ff ff    	mov    edx,DWORD PTR [rbp-0xac]
  6bfafb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6bfaff:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6bfb02:	8b 9d 6c ff ff ff    	mov    ebx,DWORD PTR [rbp-0x94]
  6bfb08:	48 8b 8d 88 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x178]
  6bfb0f:	48 63 f0             	movsxd rsi,eax
  6bfb12:	48 63 c2             	movsxd rax,edx
  6bfb15:	48 01 c0             	add    rax,rax
  6bfb18:	48 89 c2             	mov    rdx,rax
  6bfb1b:	48 c1 e2 04          	shl    rdx,0x4
  6bfb1f:	48 29 c2             	sub    rdx,rax
  6bfb22:	48 8d 04 32          	lea    rax,[rdx+rsi*1]
  6bfb26:	48 05 f0 00 00 00    	add    rax,0xf0
  6bfb2c:	89 5c 81 0c          	mov    DWORD PTR [rcx+rax*4+0xc],ebx
  6bfb30:	eb 0a                	jmp    6bfb3c <_ZN13KSkillManagerD1Ev@@Base+0x1840>
  6bfb32:	90                   	nop
  6bfb33:	eb 07                	jmp    6bfb3c <_ZN13KSkillManagerD1Ev@@Base+0x1840>
  6bfb35:	90                   	nop
  6bfb36:	eb 04                	jmp    6bfb3c <_ZN13KSkillManagerD1Ev@@Base+0x1840>
  6bfb38:	90                   	nop
  6bfb39:	eb 01                	jmp    6bfb3c <_ZN13KSkillManagerD1Ev@@Base+0x1840>
  6bfb3b:	90                   	nop
  6bfb3c:	83 45 bc 01          	add    DWORD PTR [rbp-0x44],0x1
  6bfb40:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  6bfb47:	8b 80 b8 03 00 00    	mov    eax,DWORD PTR [rax+0x3b8]
  6bfb4d:	83 c0 02             	add    eax,0x2
  6bfb50:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  6bfb53:	0f 9f c0             	setg   al
  6bfb56:	84 c0                	test   al,al
  6bfb58:	0f 85 01 f4 ff ff    	jne    6bef5f <_ZN13KSkillManagerD1Ev@@Base+0xc63>
