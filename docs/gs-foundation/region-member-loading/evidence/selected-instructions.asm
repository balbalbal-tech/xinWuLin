# Static <input> only. Nearby exported-symbol annotations are not recovered function names.

# complete member caller and plane loaders

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006cdf44 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x3c3a>:
  6cdf44:	55                   	push   rbp
  6cdf45:	48 89 e5             	mov    rbp,rsp
  6cdf48:	41 54                	push   r12
  6cdf4a:	53                   	push   rbx
  6cdf4b:	48 81 ec 10 01 00 00 	sub    rsp,0x110
  6cdf52:	48 89 bd f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],rdi
  6cdf59:	89 b5 f4 fe ff ff    	mov    DWORD PTR [rbp-0x10c],esi
  6cdf5f:	89 95 f0 fe ff ff    	mov    DWORD PTR [rbp-0x110],edx
  6cdf65:	89 8d ec fe ff ff    	mov    DWORD PTR [rbp-0x114],ecx
  6cdf6b:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6cdf6f:	48 89 c7             	mov    rdi,rax
  6cdf72:	e8 27 a7 00 00       	call   6d869e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe394>
  6cdf77:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6cdf7e:	48 89 c7             	mov    rdi,rax
  6cdf81:	e8 38 81 88 00       	call   f560be <_ZN17KStateChessConfigD1Ev@@Base+0x21f8>
  6cdf86:	8b 8d ec fe ff ff    	mov    ecx,DWORD PTR [rbp-0x114]
  6cdf8c:	48 8d 95 00 ff ff ff 	lea    rdx,[rbp-0x100]
  6cdf93:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  6cdf9a:	48 8d 35 a6 01 d0 00 	lea    rsi,[rip+0xd001a6]        # 13ce147 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xc4e7>
  6cdfa1:	48 89 c7             	mov    rdi,rax
  6cdfa4:	b8 00 00 00 00       	mov    eax,0x0
  6cdfa9:	e8 0a e0 d7 ff       	call   44bfb8 <sprintf@plt>
  6cdfae:	8b 8d f0 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x110]
  6cdfb4:	48 8d 95 50 ff ff ff 	lea    rdx,[rbp-0xb0]
  6cdfbb:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6cdfc2:	4c 8d 05 88 01 d0 00 	lea    r8,[rip+0xd00188]        # 13ce151 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xc4f1>
  6cdfc9:	48 8d 35 8e 01 d0 00 	lea    rsi,[rip+0xd0018e]        # 13ce15e <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xc4fe>
  6cdfd0:	48 89 c7             	mov    rdi,rax
  6cdfd3:	b8 00 00 00 00       	mov    eax,0x0
  6cdfd8:	e8 db df d7 ff       	call   44bfb8 <sprintf@plt>
  6cdfdd:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6cdfe4:	ba 00 00 00 00       	mov    edx,0x0
  6cdfe9:	be 00 00 00 00       	mov    esi,0x0
  6cdfee:	48 89 c7             	mov    rdi,rax
  6cdff1:	e8 91 7a 88 00       	call   f55a87 <_ZN17KStateChessConfigD1Ev@@Base+0x1bc1>
  6cdff6:	48 89 c2             	mov    rdx,rax
  6cdff9:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6cdffd:	48 89 d6             	mov    rsi,rdx
  6ce000:	48 89 c7             	mov    rdi,rax
  6ce003:	e8 c6 a6 00 00       	call   6d86ce <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe3c4>
  6ce008:	48 85 c0             	test   rax,rax
  6ce00b:	0f 95 c0             	setne  al
  6ce00e:	84 c0                	test   al,al
  6ce010:	0f 84 61 02 00 00    	je     6ce277 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x3f6d>
  6ce016:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  6ce01d:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce021:	48 89 c7             	mov    rdi,rax
  6ce024:	e8 d5 a6 00 00       	call   6d86fe <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe3f4>
  6ce029:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6ce02c:	48 83 c2 28          	add    rdx,0x28
  6ce030:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  6ce033:	48 89 c7             	mov    rdi,rax
  6ce036:	ff d2                	call   rdx
  6ce038:	83 f8 33             	cmp    eax,0x33
  6ce03b:	0f 96 c0             	setbe  al
  6ce03e:	84 c0                	test   al,al
  6ce040:	74 24                	je     6ce066 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x3d5c>
  6ce042:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6ce049:	48 05 70 01 00 00    	add    rax,0x170
  6ce04f:	ba 00 08 00 00       	mov    edx,0x800
  6ce054:	be 00 00 00 00       	mov    esi,0x0
  6ce059:	48 89 c7             	mov    rdi,rax
  6ce05c:	e8 07 d2 d7 ff       	call   44b268 <memset@plt>
  6ce061:	e9 03 02 00 00       	jmp    6ce269 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x3f5f>
  6ce066:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce06a:	48 89 c7             	mov    rdi,rax
  6ce06d:	e8 8c a6 00 00       	call   6d86fe <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe3f4>
  6ce072:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6ce075:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  6ce078:	48 8d 5d dc          	lea    rbx,[rbp-0x24]
  6ce07c:	ba 04 00 00 00       	mov    edx,0x4
  6ce081:	48 89 de             	mov    rsi,rbx
  6ce084:	48 89 c7             	mov    rdi,rax
  6ce087:	ff d1                	call   rcx
  6ce089:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6ce08c:	83 f8 06             	cmp    eax,0x6
  6ce08f:	76 55                	jbe    6ce0e6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x3ddc>
  6ce091:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce095:	48 89 c7             	mov    rdi,rax
  6ce098:	e8 61 a6 00 00       	call   6d86fe <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe3f4>
  6ce09d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6ce0a0:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  6ce0a3:	48 8d 5d a0          	lea    rbx,[rbp-0x60]
  6ce0a7:	ba 30 00 00 00       	mov    edx,0x30
  6ce0ac:	48 89 de             	mov    rsi,rbx
  6ce0af:	48 89 c7             	mov    rdi,rax
  6ce0b2:	ff d1                	call   rcx
  6ce0b4:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce0b8:	48 89 c7             	mov    rdi,rax
  6ce0bb:	e8 3e a6 00 00       	call   6d86fe <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe3f4>
  6ce0c0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6ce0c3:	48 83 c2 18          	add    rdx,0x18
  6ce0c7:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  6ce0ca:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6ce0cd:	81 c2 fa ff ff 1f    	add    edx,0x1ffffffa
  6ce0d3:	c1 e2 03             	shl    edx,0x3
  6ce0d6:	89 d3                	mov    ebx,edx
  6ce0d8:	ba 01 00 00 00       	mov    edx,0x1
  6ce0dd:	89 de                	mov    esi,ebx
  6ce0df:	48 89 c7             	mov    rdi,rax
  6ce0e2:	ff d1                	call   rcx
  6ce0e4:	eb 23                	jmp    6ce109 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x3dff>
  6ce0e6:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce0ea:	48 89 c7             	mov    rdi,rax
  6ce0ed:	e8 0c a6 00 00       	call   6d86fe <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe3f4>
  6ce0f2:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6ce0f5:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  6ce0f8:	48 8d 5d a0          	lea    rbx,[rbp-0x60]
  6ce0fc:	ba 30 00 00 00       	mov    edx,0x30
  6ce101:	48 89 de             	mov    rsi,rbx
  6ce104:	48 89 c7             	mov    rdi,rax
  6ce107:	ff d1                	call   rcx
  6ce109:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6ce10c:	89 c0                	mov    eax,eax
  6ce10e:	48 01 c0             	add    rax,rax
  6ce111:	48 83 c0 01          	add    rax,0x1
  6ce115:	c1 e0 02             	shl    eax,0x2
  6ce118:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6ce11b:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce11f:	48 89 c7             	mov    rdi,rax
  6ce122:	e8 d7 a5 00 00       	call   6d86fe <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe3f4>
  6ce127:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6ce12a:	48 83 c2 18          	add    rdx,0x18
  6ce12e:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  6ce131:	8b 55 a0             	mov    edx,DWORD PTR [rbp-0x60]
  6ce134:	03 55 ec             	add    edx,DWORD PTR [rbp-0x14]
  6ce137:	89 d3                	mov    ebx,edx
  6ce139:	ba 00 00 00 00       	mov    edx,0x0
  6ce13e:	89 de                	mov    esi,ebx
  6ce140:	48 89 c7             	mov    rdi,rax
  6ce143:	ff d1                	call   rcx
  6ce145:	8b 5d a4             	mov    ebx,DWORD PTR [rbp-0x5c]
  6ce148:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce14c:	48 89 c7             	mov    rdi,rax
  6ce14f:	e8 bc a5 00 00       	call   6d8710 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe406>
  6ce154:	48 89 c1             	mov    rcx,rax
  6ce157:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6ce15e:	89 da                	mov    edx,ebx
  6ce160:	48 89 ce             	mov    rsi,rcx
  6ce163:	48 89 c7             	mov    rdi,rax
  6ce166:	e8 7d 01 00 00       	call   6ce2e8 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x3fde>
  6ce16b:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce16f:	48 89 c7             	mov    rdi,rax
  6ce172:	e8 87 a5 00 00       	call   6d86fe <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe3f4>
  6ce177:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6ce17a:	48 83 c2 18          	add    rdx,0x18
  6ce17e:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  6ce181:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  6ce184:	03 55 ec             	add    edx,DWORD PTR [rbp-0x14]
  6ce187:	89 d3                	mov    ebx,edx
  6ce189:	ba 00 00 00 00       	mov    edx,0x0
  6ce18e:	89 de                	mov    esi,ebx
  6ce190:	48 89 c7             	mov    rdi,rax
  6ce193:	ff d1                	call   rcx
  6ce195:	8b 5d ac             	mov    ebx,DWORD PTR [rbp-0x54]
  6ce198:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce19c:	48 89 c7             	mov    rdi,rax
  6ce19f:	e8 6c a5 00 00       	call   6d8710 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe406>
  6ce1a4:	48 89 c1             	mov    rcx,rax
  6ce1a7:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6ce1ae:	89 da                	mov    edx,ebx
  6ce1b0:	48 89 ce             	mov    rsi,rcx
  6ce1b3:	48 89 c7             	mov    rdi,rax
  6ce1b6:	e8 a7 01 00 00       	call   6ce362 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4058>
  6ce1bb:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce1bf:	48 89 c7             	mov    rdi,rax
  6ce1c2:	e8 37 a5 00 00       	call   6d86fe <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe3f4>
  6ce1c7:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6ce1ca:	48 83 c2 18          	add    rdx,0x18
  6ce1ce:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  6ce1d1:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  6ce1d4:	03 55 ec             	add    edx,DWORD PTR [rbp-0x14]
  6ce1d7:	89 d3                	mov    ebx,edx
  6ce1d9:	ba 00 00 00 00       	mov    edx,0x0
  6ce1de:	89 de                	mov    esi,ebx
  6ce1e0:	48 89 c7             	mov    rdi,rax
  6ce1e3:	ff d1                	call   rcx
  6ce1e5:	44 8b 65 b4          	mov    r12d,DWORD PTR [rbp-0x4c]
  6ce1e9:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce1ed:	48 89 c7             	mov    rdi,rax
  6ce1f0:	e8 1b a5 00 00       	call   6d8710 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe406>
  6ce1f5:	48 89 c2             	mov    rdx,rax
  6ce1f8:	8b 9d f4 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x10c]
  6ce1fe:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6ce205:	44 89 e1             	mov    ecx,r12d
  6ce208:	89 de                	mov    esi,ebx
  6ce20a:	48 89 c7             	mov    rdi,rax
  6ce20d:	e8 98 02 00 00       	call   6ce4aa <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x41a0>
  6ce212:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce216:	48 89 c7             	mov    rdi,rax
  6ce219:	e8 e0 a4 00 00       	call   6d86fe <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe3f4>
  6ce21e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6ce221:	48 83 c2 18          	add    rdx,0x18
  6ce225:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  6ce228:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  6ce22b:	03 55 ec             	add    edx,DWORD PTR [rbp-0x14]
  6ce22e:	89 d3                	mov    ebx,edx
  6ce230:	ba 00 00 00 00       	mov    edx,0x0
  6ce235:	89 de                	mov    esi,ebx
  6ce237:	48 89 c7             	mov    rdi,rax
  6ce23a:	ff d1                	call   rcx
  6ce23c:	44 8b 65 bc          	mov    r12d,DWORD PTR [rbp-0x44]
  6ce240:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce244:	48 89 c7             	mov    rdi,rax
  6ce247:	e8 c4 a4 00 00       	call   6d8710 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe406>
  6ce24c:	48 89 c2             	mov    rdx,rax
  6ce24f:	8b 9d f4 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x10c]
  6ce255:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6ce25c:	44 89 e1             	mov    ecx,r12d
  6ce25f:	89 de                	mov    esi,ebx
  6ce261:	48 89 c7             	mov    rdi,rax
  6ce264:	e8 07 04 00 00       	call   6ce670 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4366>
  6ce269:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce26d:	48 89 c7             	mov    rdi,rax
  6ce270:	e8 ad a4 00 00       	call   6d8722 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe418>
  6ce275:	eb 32                	jmp    6ce2a9 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x3f9f>
  6ce277:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6ce27e:	ba 00 00 00 00       	mov    edx,0x0
  6ce283:	be 00 00 00 00       	mov    esi,0x0
  6ce288:	48 89 c7             	mov    rdi,rax
  6ce28b:	e8 58 00 00 00       	call   6ce2e8 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x3fde>
  6ce290:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6ce297:	ba 00 00 00 00       	mov    edx,0x0
  6ce29c:	be 00 00 00 00       	mov    esi,0x0
  6ce2a1:	48 89 c7             	mov    rdi,rax
  6ce2a4:	e8 b9 00 00 00       	call   6ce362 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4058>
  6ce2a9:	bb 01 00 00 00       	mov    ebx,0x1
  6ce2ae:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce2b2:	48 89 c7             	mov    rdi,rax
  6ce2b5:	e8 fa a3 00 00       	call   6d86b4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe3aa>
  6ce2ba:	89 d8                	mov    eax,ebx
  6ce2bc:	48 81 c4 10 01 00 00 	add    rsp,0x110
  6ce2c3:	5b                   	pop    rbx
  6ce2c4:	41 5c                	pop    r12
  6ce2c6:	c9                   	leave
  6ce2c7:	c3                   	ret
  6ce2c8:	89 d3                	mov    ebx,edx
  6ce2ca:	49 89 c4             	mov    r12,rax
  6ce2cd:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce2d1:	48 89 c7             	mov    rdi,rax
  6ce2d4:	e8 db a3 00 00       	call   6d86b4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe3aa>
  6ce2d9:	4c 89 e0             	mov    rax,r12
  6ce2dc:	48 63 d3             	movsxd rdx,ebx
  6ce2df:	48 89 c7             	mov    rdi,rax
  6ce2e2:	e8 41 d5 d7 ff       	call   44b828 <_Unwind_Resume@plt>
  6ce2e7:	90                   	nop
  6ce2e8:	55                   	push   rbp
  6ce2e9:	48 89 e5             	mov    rbp,rsp
  6ce2ec:	53                   	push   rbx
  6ce2ed:	48 83 ec 28          	sub    rsp,0x28
  6ce2f1:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6ce2f5:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  6ce2f9:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  6ce2fc:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6ce301:	74 09                	je     6ce30c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4002>
  6ce303:	81 7d dc 00 08 00 00 	cmp    DWORD PTR [rbp-0x24],0x800
  6ce30a:	74 23                	je     6ce32f <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4025>
  6ce30c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6ce310:	48 05 70 01 00 00    	add    rax,0x170
  6ce316:	ba 00 08 00 00       	mov    edx,0x800
  6ce31b:	be 00 00 00 00       	mov    esi,0x0
  6ce320:	48 89 c7             	mov    rdi,rax
  6ce323:	e8 40 cf d7 ff       	call   44b268 <memset@plt>
  6ce328:	b8 00 00 00 00       	mov    eax,0x0
  6ce32d:	eb 2b                	jmp    6ce35a <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4050>
  6ce32f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6ce333:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce336:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce339:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6ce33d:	48 8d 9a 70 01 00 00 	lea    rbx,[rdx+0x170]
  6ce344:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  6ce348:	ba 00 08 00 00       	mov    edx,0x800
  6ce34d:	48 89 de             	mov    rsi,rbx
  6ce350:	48 89 cf             	mov    rdi,rcx
  6ce353:	ff d0                	call   rax
  6ce355:	b8 01 00 00 00       	mov    eax,0x1
  6ce35a:	48 83 c4 28          	add    rsp,0x28
  6ce35e:	5b                   	pop    rbx
  6ce35f:	c9                   	leave
  6ce360:	c3                   	ret
  6ce361:	90                   	nop
  6ce362:	55                   	push   rbp
  6ce363:	48 89 e5             	mov    rbp,rsp
  6ce366:	53                   	push   rbx
  6ce367:	48 83 ec 58          	sub    rsp,0x58
  6ce36b:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  6ce36f:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  6ce373:	89 55 ac             	mov    DWORD PTR [rbp-0x54],edx
  6ce376:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6ce37a:	48 05 70 09 00 00    	add    rax,0x970
  6ce380:	ba 00 08 00 00       	mov    edx,0x800
  6ce385:	be 00 00 00 00       	mov    esi,0x0
  6ce38a:	48 89 c7             	mov    rdi,rax
  6ce38d:	e8 d6 ce d7 ff       	call   44b268 <memset@plt>
  6ce392:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  6ce397:	74 06                	je     6ce39f <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4095>
  6ce399:	83 7d ac 0b          	cmp    DWORD PTR [rbp-0x54],0xb
  6ce39d:	77 0a                	ja     6ce3a9 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x409f>
  6ce39f:	b8 00 00 00 00       	mov    eax,0x0
  6ce3a4:	e9 fa 00 00 00       	jmp    6ce4a3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4199>
  6ce3a9:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6ce3ad:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce3b0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce3b3:	48 8d 5d d0          	lea    rbx,[rbp-0x30]
  6ce3b7:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  6ce3bb:	ba 0c 00 00 00       	mov    edx,0xc
  6ce3c0:	48 89 de             	mov    rsi,rbx
  6ce3c3:	48 89 cf             	mov    rdi,rcx
  6ce3c6:	ff d0                	call   rax
  6ce3c8:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6ce3cb:	89 c0                	mov    eax,eax
  6ce3cd:	48 c1 e0 03          	shl    rax,0x3
  6ce3d1:	48 8d 50 0c          	lea    rdx,[rax+0xc]
  6ce3d5:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  6ce3d8:	48 39 c2             	cmp    rdx,rax
  6ce3db:	74 0a                	je     6ce3e7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x40dd>
  6ce3dd:	b8 00 00 00 00       	mov    eax,0x0
  6ce3e2:	e9 bc 00 00 00       	jmp    6ce4a3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4199>
  6ce3e7:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  6ce3ee:	e9 9a 00 00 00       	jmp    6ce48d <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4183>
  6ce3f3:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6ce3f7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce3fa:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce3fd:	48 8d 5d c0          	lea    rbx,[rbp-0x40]
  6ce401:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  6ce405:	ba 08 00 00 00       	mov    edx,0x8
  6ce40a:	48 89 de             	mov    rsi,rbx
  6ce40d:	48 89 cf             	mov    rdi,rcx
  6ce410:	ff d0                	call   rax
  6ce412:	0f b6 45 c1          	movzx  eax,BYTE PTR [rbp-0x3f]
  6ce416:	3c 1f                	cmp    al,0x1f
  6ce418:	77 6b                	ja     6ce485 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x417b>
  6ce41a:	0f b6 45 c0          	movzx  eax,BYTE PTR [rbp-0x40]
  6ce41e:	0f b6 d0             	movzx  edx,al
  6ce421:	0f b6 45 c2          	movzx  eax,BYTE PTR [rbp-0x3e]
  6ce425:	0f b6 c0             	movzx  eax,al
  6ce428:	8d 04 02             	lea    eax,[rdx+rax*1]
  6ce42b:	83 e8 01             	sub    eax,0x1
  6ce42e:	83 f8 0f             	cmp    eax,0xf
  6ce431:	7f 55                	jg     6ce488 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x417e>
  6ce433:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6ce43a:	eb 36                	jmp    6ce472 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4168>
  6ce43c:	0f b6 45 c0          	movzx  eax,BYTE PTR [rbp-0x40]
  6ce440:	0f b6 c0             	movzx  eax,al
  6ce443:	89 c3                	mov    ebx,eax
  6ce445:	03 5d ec             	add    ebx,DWORD PTR [rbp-0x14]
  6ce448:	0f b6 45 c1          	movzx  eax,BYTE PTR [rbp-0x3f]
  6ce44c:	0f b6 c8             	movzx  ecx,al
  6ce44f:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6ce452:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6ce456:	48 63 c9             	movsxd rcx,ecx
  6ce459:	48 63 db             	movsxd rbx,ebx
  6ce45c:	48 c1 e3 05          	shl    rbx,0x5
  6ce460:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6ce464:	48 81 c1 5c 02 00 00 	add    rcx,0x25c
  6ce46b:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  6ce46e:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6ce472:	0f b6 45 c2          	movzx  eax,BYTE PTR [rbp-0x3e]
  6ce476:	0f b6 c0             	movzx  eax,al
  6ce479:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  6ce47c:	0f 9f c0             	setg   al
  6ce47f:	84 c0                	test   al,al
  6ce481:	75 b9                	jne    6ce43c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4132>
  6ce483:	eb 04                	jmp    6ce489 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x417f>
  6ce485:	90                   	nop
  6ce486:	eb 01                	jmp    6ce489 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x417f>
  6ce488:	90                   	nop
  6ce489:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  6ce48d:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6ce490:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  6ce493:	0f 9f c0             	setg   al
  6ce496:	84 c0                	test   al,al
  6ce498:	0f 85 55 ff ff ff    	jne    6ce3f3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x40e9>
  6ce49e:	b8 01 00 00 00       	mov    eax,0x1
  6ce4a3:	48 83 c4 58          	add    rsp,0x58
  6ce4a7:	5b                   	pop    rbx
  6ce4a8:	c9                   	leave
  6ce4a9:	c3                   	ret

# NPC header signed empty branch and first callbacks

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006ce4aa <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x41a0>:
  6ce4aa:	55                   	push   rbp
  6ce4ab:	48 89 e5             	mov    rbp,rsp
  6ce4ae:	53                   	push   rbx
  6ce4af:	48 81 ec 18 01 00 00 	sub    rsp,0x118
  6ce4b6:	48 89 bd f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],rdi
  6ce4bd:	89 b5 f4 fe ff ff    	mov    DWORD PTR [rbp-0x10c],esi
  6ce4c3:	48 89 95 e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],rdx
  6ce4ca:	89 8d e4 fe ff ff    	mov    DWORD PTR [rbp-0x11c],ecx
  6ce4d0:	48 83 bd e8 fe ff ff 	cmp    QWORD PTR [rbp-0x118],0x0
  6ce4d7:	00 
  6ce4d8:	74 09                	je     6ce4e3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x41d9>
  6ce4da:	83 bd e4 fe ff ff 0b 	cmp    DWORD PTR [rbp-0x11c],0xb
  6ce4e1:	77 0a                	ja     6ce4ed <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x41e3>
  6ce4e3:	b8 00 00 00 00       	mov    eax,0x0
  6ce4e8:	e9 79 01 00 00       	jmp    6ce666 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x435c>
  6ce4ed:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  6ce4f4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce4f7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce4fa:	48 8d 5d d0          	lea    rbx,[rbp-0x30]
  6ce4fe:	48 8b 8d e8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x118]
  6ce505:	ba 0c 00 00 00       	mov    edx,0xc
  6ce50a:	48 89 de             	mov    rsi,rbx
  6ce50d:	48 89 cf             	mov    rdi,rcx
  6ce510:	ff d0                	call   rax
  6ce512:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6ce519:	e9 32 01 00 00       	jmp    6ce650 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4346>
  6ce51e:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  6ce525:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce528:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce52b:	48 8d 9d 00 ff ff ff 	lea    rbx,[rbp-0x100]
  6ce532:	48 8b 8d e8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x118]
  6ce539:	ba 50 00 00 00       	mov    edx,0x50
  6ce53e:	48 89 de             	mov    rsi,rbx
  6ce541:	48 89 cf             	mov    rdi,rcx
  6ce544:	ff d0                	call   rax
  6ce546:	0f b7 85 4e ff ff ff 	movzx  eax,WORD PTR [rbp-0xb2]
  6ce54d:	66 83 f8 7f          	cmp    ax,0x7f
  6ce551:	77 74                	ja     6ce5c7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x42bd>
  6ce553:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  6ce55a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce55d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce560:	0f b7 95 4e ff ff ff 	movzx  edx,WORD PTR [rbp-0xb2]
  6ce567:	0f b7 d2             	movzx  edx,dx
  6ce56a:	48 8d 8d 00 ff ff ff 	lea    rcx,[rbp-0x100]
  6ce571:	48 8d 59 50          	lea    rbx,[rcx+0x50]
  6ce575:	48 8b 8d e8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x118]
  6ce57c:	48 89 de             	mov    rsi,rbx
  6ce57f:	48 89 cf             	mov    rdi,rcx
  6ce582:	ff d0                	call   rax
  6ce584:	0f b7 85 4e ff ff ff 	movzx  eax,WORD PTR [rbp-0xb2]
  6ce58b:	0f b7 c0             	movzx  eax,ax
  6ce58e:	48 98                	cdqe
  6ce590:	c6 84 05 50 ff ff ff 	mov    BYTE PTR [rbp+rax*1-0xb0],0x0
  6ce597:	00 
  6ce598:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6ce59f:	48 83 c0 50          	add    rax,0x50
  6ce5a3:	48 89 c6             	mov    rsi,rax
  6ce5a6:	48 8b 05 f3 ec 7b 01 	mov    rax,QWORD PTR [rip+0x17becf3]        # 1e8d2a0 <g_LuaScript@@Base-0x283de0>
  6ce5ad:	48 89 c7             	mov    rdi,rax
  6ce5b0:	e8 97 7f 02 00       	call   6f654c <_ZN11KSortScriptD1Ev@@Base+0xc60>
  6ce5b5:	85 c0                	test   eax,eax
  6ce5b7:	0f 94 c0             	sete   al
  6ce5ba:	84 c0                	test   al,al
  6ce5bc:	74 10                	je     6ce5ce <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x42c4>
  6ce5be:	c6 85 50 ff ff ff 00 	mov    BYTE PTR [rbp-0xb0],0x0
  6ce5c5:	eb 07                	jmp    6ce5ce <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x42c4>
  6ce5c7:	c6 85 50 ff ff ff 00 	mov    BYTE PTR [rbp-0xb0],0x0
  6ce5ce:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6ce5d5:	48 8d 95 00 ff ff ff 	lea    rdx,[rbp-0x100]
  6ce5dc:	48 8d 5a 20          	lea    rbx,[rdx+0x20]
  6ce5e0:	41 b8 20 00 00 00    	mov    r8d,0x20
  6ce5e6:	b9 20 00 00 00       	mov    ecx,0x20
  6ce5eb:	48 89 c2             	mov    rdx,rax
  6ce5ee:	48 89 de             	mov    rsi,rbx
  6ce5f1:	48 8b 05 d0 fe 7b 01 	mov    rax,QWORD PTR [rip+0x17bfed0]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ce5f8:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6ce5fc:	e8 55 fc df ff       	call   4ce256 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf1dc>
  6ce601:	48 8d 95 00 ff ff ff 	lea    rdx,[rbp-0x100]
  6ce608:	8b 85 f4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x10c]
  6ce60e:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  6ce614:	b9 01 00 00 00       	mov    ecx,0x1
  6ce619:	89 c6                	mov    esi,eax
  6ce61b:	48 8b 05 a6 fe 7b 01 	mov    rax,QWORD PTR [rip+0x17bfea6]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ce622:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6ce626:	e8 33 c2 df ff       	call   4ca85e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb7e4>
  6ce62b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6ce62f:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6ce634:	74 16                	je     6ce64c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4342>
  6ce636:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6ce63a:	ba 01 00 00 00       	mov    edx,0x1
  6ce63f:	be 00 00 00 80       	mov    esi,0x80000000
  6ce644:	48 89 c7             	mov    rdi,rax
  6ce647:	e8 4c ad ed ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  6ce64c:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6ce650:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6ce653:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  6ce656:	0f 9f c0             	setg   al
  6ce659:	84 c0                	test   al,al
  6ce65b:	0f 85 bd fe ff ff    	jne    6ce51e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4214>
  6ce661:	b8 01 00 00 00       	mov    eax,0x1
  6ce666:	48 81 c4 18 01 00 00 	add    rsp,0x118
  6ce66d:	5b                   	pop    rbx
  6ce66e:	c9                   	leave
  6ce66f:	c3                   	ret

# object forwarder

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006ce670 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4366>:
  6ce670:	55                   	push   rbp
  6ce671:	48 89 e5             	mov    rbp,rsp
  6ce674:	48 83 ec 20          	sub    rsp,0x20
  6ce678:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6ce67c:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  6ce67f:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  6ce683:	89 4d e4             	mov    DWORD PTR [rbp-0x1c],ecx
  6ce686:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  6ce689:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6ce68d:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6ce690:	89 c6                	mov    esi,eax
  6ce692:	48 8b 05 87 dc 7b 01 	mov    rax,QWORD PTR [rip+0x17bdc87]        # 1e8c320 <g_ObjSet@@Base-0xb4da40>
  6ce699:	48 89 c7             	mov    rdi,rax
  6ce69c:	e8 cf 48 0e 00       	call   7b2f70 <_ZN10KObjectSetD1Ev@@Base+0x1338>
  6ce6a1:	c9                   	leave
  6ce6a2:	c3                   	ret

# object unsigned empty entry

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000007b2f70 <_ZN10KObjectSetD1Ev@@Base+0x1338>:
  7b2f70:	55                   	push   rbp
  7b2f71:	48 89 e5             	mov    rbp,rsp
  7b2f74:	53                   	push   rbx
  7b2f75:	48 81 ec 18 02 00 00 	sub    rsp,0x218
  7b2f7c:	48 89 bd 78 fe ff ff 	mov    QWORD PTR [rbp-0x188],rdi
  7b2f83:	89 b5 74 fe ff ff    	mov    DWORD PTR [rbp-0x18c],esi
  7b2f89:	48 89 95 68 fe ff ff 	mov    QWORD PTR [rbp-0x198],rdx
  7b2f90:	89 8d 64 fe ff ff    	mov    DWORD PTR [rbp-0x19c],ecx
  7b2f96:	48 83 bd 68 fe ff ff 	cmp    QWORD PTR [rbp-0x198],0x0
  7b2f9d:	00 
  7b2f9e:	74 09                	je     7b2fa9 <_ZN10KObjectSetD1Ev@@Base+0x1371>
  7b2fa0:	83 bd 64 fe ff ff 0b 	cmp    DWORD PTR [rbp-0x19c],0xb
  7b2fa7:	77 0a                	ja     7b2fb3 <_ZN10KObjectSetD1Ev@@Base+0x137b>
  7b2fa9:	b8 00 00 00 00       	mov    eax,0x0
  7b2fae:	e9 7d 03 00 00       	jmp    7b3330 <_ZN10KObjectSetD1Ev@@Base+0x16f8>
  7b2fb3:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  7b2fba:	48 8b 00             	mov    rax,QWORD PTR [rax]
  7b2fbd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  7b2fc0:	48 8d 5d d0          	lea    rbx,[rbp-0x30]
  7b2fc4:	48 8b 8d 68 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x198]
  7b2fcb:	ba 0c 00 00 00       	mov    edx,0xc
  7b2fd0:	48 89 de             	mov    rsi,rbx
  7b2fd3:	48 89 cf             	mov    rdi,rcx
  7b2fd6:	ff d0                	call   rax
  7b2fd8:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  7b2fdf:	e9 36 03 00 00       	jmp    7b331a <_ZN10KObjectSetD1Ev@@Base+0x16e2>

# object unsigned loop end

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000007b3316 <_ZN10KObjectSetD1Ev@@Base+0x16de>:
  7b3316:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  7b331a:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  7b331d:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  7b3320:	0f 97 c0             	seta   al
  7b3323:	84 c0                	test   al,al
  7b3325:	0f 85 b9 fc ff ff    	jne    7b2fe4 <_ZN10KObjectSetD1Ev@@Base+0x13ac>
  7b332b:	b8 01 00 00 00       	mov    eax,0x1
  7b3330:	48 81 c4 18 02 00 00 	add    rsp,0x218
  7b3337:	5b                   	pop    rbx
  7b3338:	c9                   	leave
  7b3339:	c3                   	ret

# nullable file holder closure

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006d869e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe394>:
  6d869e:	55                   	push   rbp
  6d869f:	48 89 e5             	mov    rbp,rsp
  6d86a2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d86a6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d86aa:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  6d86b1:	c9                   	leave
  6d86b2:	c3                   	ret
  6d86b3:	90                   	nop
  6d86b4:	55                   	push   rbp
  6d86b5:	48 89 e5             	mov    rbp,rsp
  6d86b8:	48 83 ec 10          	sub    rsp,0x10
  6d86bc:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d86c0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d86c4:	48 89 c7             	mov    rdi,rax
  6d86c7:	e8 56 00 00 00       	call   6d8722 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe418>
  6d86cc:	c9                   	leave
  6d86cd:	c3                   	ret
  6d86ce:	55                   	push   rbp
  6d86cf:	48 89 e5             	mov    rbp,rsp
  6d86d2:	48 83 ec 10          	sub    rsp,0x10
  6d86d6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d86da:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  6d86de:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d86e2:	48 89 c7             	mov    rdi,rax
  6d86e5:	e8 38 00 00 00       	call   6d8722 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe418>
  6d86ea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d86ee:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  6d86f2:	48 89 10             	mov    QWORD PTR [rax],rdx
  6d86f5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d86f9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d86fc:	c9                   	leave
  6d86fd:	c3                   	ret
  6d86fe:	55                   	push   rbp
  6d86ff:	48 89 e5             	mov    rbp,rsp
  6d8702:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d8706:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d870a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d870d:	c9                   	leave
  6d870e:	c3                   	ret
  6d870f:	90                   	nop
  6d8710:	55                   	push   rbp
  6d8711:	48 89 e5             	mov    rbp,rsp
  6d8714:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d8718:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d871c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d871f:	c9                   	leave
  6d8720:	c3                   	ret
  6d8721:	90                   	nop
  6d8722:	55                   	push   rbp
  6d8723:	48 89 e5             	mov    rbp,rsp
  6d8726:	48 83 ec 10          	sub    rsp,0x10
  6d872a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d872e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d8732:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d8735:	48 85 c0             	test   rax,rax
  6d8738:	74 28                	je     6d8762 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe458>
  6d873a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d873e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d8741:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d8744:	48 83 c0 60          	add    rax,0x60
  6d8748:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d874b:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  6d874f:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  6d8752:	48 89 d7             	mov    rdi,rdx
  6d8755:	ff d0                	call   rax
  6d8757:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d875b:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  6d8762:	c9                   	leave
  6d8763:	c3                   	ret

# prefix copy getter

<input>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f560be <_ZN17KStateChessConfigD1Ev@@Base+0x21f8>:
  f560be:	55                   	push   rbp
  f560bf:	48 89 e5             	mov    rbp,rsp
  f560c2:	48 83 ec 10          	sub    rsp,0x10
  f560c6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f560ca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f560ce:	48 8d 35 6b 6b f4 00 	lea    rsi,[rip+0xf46b6b]        # 1e9cc40 <g_BitMaskTable@@Base+0x2e0>
  f560d5:	48 89 c7             	mov    rdi,rax
  f560d8:	e8 0b 53 4f ff       	call   44b3e8 <strcpy@plt>
  f560dd:	c9                   	leave
  f560de:	c3                   	ret

# member caller operands

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006dac76 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1096c>:
  6dac76:	48 8d 85 90 fd ff ff 	lea    rax,[rbp-0x270]
  6dac7d:	48 89 c7             	mov    rdi,rax
  6dac80:	e8 1e b3 87 00       	call   f55fa3 <_ZN17KStateChessConfigD1Ev@@Base+0x20dd>
  6dac85:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dac8c:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6dac8f:	89 c1                	mov    ecx,eax
  6dac91:	03 4d bc             	add    ecx,DWORD PTR [rbp-0x44]
  6dac94:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dac9b:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6dac9e:	89 c2                	mov    edx,eax
  6daca0:	03 55 b8             	add    edx,DWORD PTR [rbp-0x48]
  6daca3:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dacaa:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6dacad:	48 8b 9d 88 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x278]
  6dacb4:	48 8b 73 18          	mov    rsi,QWORD PTR [rbx+0x18]
  6dacb8:	48 8b 9d 88 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x278]
  6dacbf:	8b 5b 20             	mov    ebx,DWORD PTR [rbx+0x20]
  6dacc2:	0f af 5d bc          	imul   ebx,DWORD PTR [rbp-0x44]
  6dacc6:	03 5d b8             	add    ebx,DWORD PTR [rbp-0x48]
  6dacc9:	48 63 db             	movsxd rbx,ebx
  6daccc:	48 69 db 88 1f 00 00 	imul   rbx,rbx,0x1f88
  6dacd3:	48 8d 1c 1e          	lea    rbx,[rsi+rbx*1]
  6dacd7:	89 c6                	mov    esi,eax
  6dacd9:	48 89 df             	mov    rdi,rbx
  6dacdc:	e8 63 32 ff ff       	call   6cdf44 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x3c3a>
