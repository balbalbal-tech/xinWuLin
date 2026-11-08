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
  6cdf72:	e8 27 a7 00 00       	call   6d869e
  6cdf77:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6cdf7e:	48 89 c7             	mov    rdi,rax
  6cdf81:	e8 38 81 88 00       	call   f560be
  6cdf86:	8b 8d ec fe ff ff    	mov    ecx,DWORD PTR [rbp-0x114]
  6cdf8c:	48 8d 95 00 ff ff ff 	lea    rdx,[rbp-0x100]
  6cdf93:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  6cdf9a:	48 8d 35 a6 01 d0 00 	lea    rsi,[rip+0xd001a6]        # 13ce147
  6cdfa1:	48 89 c7             	mov    rdi,rax
  6cdfa4:	b8 00 00 00 00       	mov    eax,0x0
  6cdfa9:	e8 0a e0 d7 ff       	call   44bfb8
  6cdfae:	8b 8d f0 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x110]
  6cdfb4:	48 8d 95 50 ff ff ff 	lea    rdx,[rbp-0xb0]
  6cdfbb:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6cdfc2:	4c 8d 05 88 01 d0 00 	lea    r8,[rip+0xd00188]        # 13ce151
  6cdfc9:	48 8d 35 8e 01 d0 00 	lea    rsi,[rip+0xd0018e]        # 13ce15e
  6cdfd0:	48 89 c7             	mov    rdi,rax
  6cdfd3:	b8 00 00 00 00       	mov    eax,0x0
  6cdfd8:	e8 db df d7 ff       	call   44bfb8
  6cdfdd:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6cdfe4:	ba 00 00 00 00       	mov    edx,0x0
  6cdfe9:	be 00 00 00 00       	mov    esi,0x0
  6cdfee:	48 89 c7             	mov    rdi,rax
  6cdff1:	e8 91 7a 88 00       	call   f55a87
  6cdff6:	48 89 c2             	mov    rdx,rax
  6cdff9:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6cdffd:	48 89 d6             	mov    rsi,rdx
  6ce000:	48 89 c7             	mov    rdi,rax
  6ce003:	e8 c6 a6 00 00       	call   6d86ce
  6ce008:	48 85 c0             	test   rax,rax
  6ce00b:	0f 95 c0             	setne  al
  6ce00e:	84 c0                	test   al,al
  6ce010:	0f 84 61 02 00 00    	je     6ce277
  6ce016:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  6ce01d:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce021:	48 89 c7             	mov    rdi,rax
  6ce024:	e8 d5 a6 00 00       	call   6d86fe
  6ce029:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6ce02c:	48 83 c2 28          	add    rdx,0x28
  6ce030:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  6ce033:	48 89 c7             	mov    rdi,rax
  6ce036:	ff d2                	call   rdx
  6ce038:	83 f8 33             	cmp    eax,0x33
  6ce03b:	0f 96 c0             	setbe  al
  6ce03e:	84 c0                	test   al,al
  6ce040:	74 24                	je     6ce066
  6ce042:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6ce049:	48 05 70 01 00 00    	add    rax,0x170
  6ce04f:	ba 00 08 00 00       	mov    edx,0x800
  6ce054:	be 00 00 00 00       	mov    esi,0x0
  6ce059:	48 89 c7             	mov    rdi,rax
  6ce05c:	e8 07 d2 d7 ff       	call   44b268
  6ce061:	e9 03 02 00 00       	jmp    6ce269
  6ce066:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce06a:	48 89 c7             	mov    rdi,rax
  6ce06d:	e8 8c a6 00 00       	call   6d86fe
  6ce072:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6ce075:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  6ce078:	48 8d 5d dc          	lea    rbx,[rbp-0x24]
  6ce07c:	ba 04 00 00 00       	mov    edx,0x4
  6ce081:	48 89 de             	mov    rsi,rbx
  6ce084:	48 89 c7             	mov    rdi,rax
  6ce087:	ff d1                	call   rcx
  6ce089:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6ce08c:	83 f8 06             	cmp    eax,0x6
  6ce08f:	76 55                	jbe    6ce0e6
  6ce091:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce095:	48 89 c7             	mov    rdi,rax
  6ce098:	e8 61 a6 00 00       	call   6d86fe
  6ce09d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6ce0a0:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  6ce0a3:	48 8d 5d a0          	lea    rbx,[rbp-0x60]
  6ce0a7:	ba 30 00 00 00       	mov    edx,0x30
  6ce0ac:	48 89 de             	mov    rsi,rbx
  6ce0af:	48 89 c7             	mov    rdi,rax
  6ce0b2:	ff d1                	call   rcx
  6ce0b4:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce0b8:	48 89 c7             	mov    rdi,rax
  6ce0bb:	e8 3e a6 00 00       	call   6d86fe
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
  6ce0e4:	eb 23                	jmp    6ce109
  6ce0e6:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce0ea:	48 89 c7             	mov    rdi,rax
  6ce0ed:	e8 0c a6 00 00       	call   6d86fe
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
  6ce122:	e8 d7 a5 00 00       	call   6d86fe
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
  6ce14f:	e8 bc a5 00 00       	call   6d8710
  6ce154:	48 89 c1             	mov    rcx,rax
  6ce157:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6ce15e:	89 da                	mov    edx,ebx
  6ce160:	48 89 ce             	mov    rsi,rcx
  6ce163:	48 89 c7             	mov    rdi,rax
  6ce166:	e8 7d 01 00 00       	call   6ce2e8
  6ce16b:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce16f:	48 89 c7             	mov    rdi,rax
  6ce172:	e8 87 a5 00 00       	call   6d86fe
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
  6ce19f:	e8 6c a5 00 00       	call   6d8710
  6ce1a4:	48 89 c1             	mov    rcx,rax
  6ce1a7:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6ce1ae:	89 da                	mov    edx,ebx
  6ce1b0:	48 89 ce             	mov    rsi,rcx
  6ce1b3:	48 89 c7             	mov    rdi,rax
  6ce1b6:	e8 a7 01 00 00       	call   6ce362
  6ce1bb:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce1bf:	48 89 c7             	mov    rdi,rax
  6ce1c2:	e8 37 a5 00 00       	call   6d86fe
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
  6ce1f0:	e8 1b a5 00 00       	call   6d8710
  6ce1f5:	48 89 c2             	mov    rdx,rax
  6ce1f8:	8b 9d f4 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x10c]
  6ce1fe:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6ce205:	44 89 e1             	mov    ecx,r12d
  6ce208:	89 de                	mov    esi,ebx
  6ce20a:	48 89 c7             	mov    rdi,rax
  6ce20d:	e8 98 02 00 00       	call   6ce4aa
  6ce212:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce216:	48 89 c7             	mov    rdi,rax
  6ce219:	e8 e0 a4 00 00       	call   6d86fe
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
  6ce247:	e8 c4 a4 00 00       	call   6d8710
  6ce24c:	48 89 c2             	mov    rdx,rax
  6ce24f:	8b 9d f4 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x10c]
  6ce255:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6ce25c:	44 89 e1             	mov    ecx,r12d
  6ce25f:	89 de                	mov    esi,ebx
  6ce261:	48 89 c7             	mov    rdi,rax
  6ce264:	e8 07 04 00 00       	call   6ce670
  6ce269:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce26d:	48 89 c7             	mov    rdi,rax
  6ce270:	e8 ad a4 00 00       	call   6d8722
  6ce275:	eb 32                	jmp    6ce2a9
  6ce277:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6ce27e:	ba 00 00 00 00       	mov    edx,0x0
  6ce283:	be 00 00 00 00       	mov    esi,0x0
  6ce288:	48 89 c7             	mov    rdi,rax
  6ce28b:	e8 58 00 00 00       	call   6ce2e8
  6ce290:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6ce297:	ba 00 00 00 00       	mov    edx,0x0
  6ce29c:	be 00 00 00 00       	mov    esi,0x0
  6ce2a1:	48 89 c7             	mov    rdi,rax
  6ce2a4:	e8 b9 00 00 00       	call   6ce362
  6ce2a9:	bb 01 00 00 00       	mov    ebx,0x1
  6ce2ae:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6ce2b2:	48 89 c7             	mov    rdi,rax
  6ce2b5:	e8 fa a3 00 00       	call   6d86b4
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
  6ce2d4:	e8 db a3 00 00       	call   6d86b4
  6ce2d9:	4c 89 e0             	mov    rax,r12
  6ce2dc:	48 63 d3             	movsxd rdx,ebx
  6ce2df:	48 89 c7             	mov    rdi,rax
  6ce2e2:	e8 41 d5 d7 ff       	call   44b828
