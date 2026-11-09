
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

00000000004b306a <.data+0xb306a>:
  4b306a:	55                   	push   rbp
  4b306b:	48 89 e5             	mov    rbp,rsp
  4b306e:	48 81 ec 40 01 00 00 	sub    rsp,0x140
  4b3075:	48 89 bd d8 fe ff ff 	mov    QWORD PTR [rbp-0x128],rdi
  4b307c:	48 89 b5 d0 fe ff ff 	mov    QWORD PTR [rbp-0x130],rsi
  4b3083:	89 95 cc fe ff ff    	mov    DWORD PTR [rbp-0x134],edx
  4b3089:	48 83 bd d0 fe ff ff 	cmp    QWORD PTR [rbp-0x130],0x0
  4b3090:	00 
  4b3091:	0f 84 1e 01 00 00    	je     0x4b31b5
  4b3097:	48 8b 85 d0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x130]
  4b309e:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4b30a1:	84 c0                	test   al,al
  4b30a3:	0f 84 0c 01 00 00    	je     0x4b31b5
  4b30a9:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  4b30b0:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  4b30b7:	83 bd cc fe ff ff 00 	cmp    DWORD PTR [rbp-0x134],0x0
  4b30be:	74 64                	je     0x4b3124
  4b30c0:	48 8b 85 d0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x130]
  4b30c7:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4b30cb:	eb 42                	jmp    0x4b310f
  4b30cd:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  4b30d1:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b30d5:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4b30d8:	0f be c0             	movsx  eax,al
  4b30db:	0f af 45 fc          	imul   eax,DWORD PTR [rbp-0x4]
  4b30df:	89 c2                	mov    edx,eax
  4b30e1:	03 55 ec             	add    edx,DWORD PTR [rbp-0x14]
  4b30e4:	81 fa 0b 00 00 80    	cmp    edx,0x8000000b
  4b30ea:	0f 93 c0             	setae  al
  4b30ed:	0f b6 c0             	movzx  eax,al
  4b30f0:	69 c0 0b 00 00 80    	imul   eax,eax,0x8000000b
  4b30f6:	89 d1                	mov    ecx,edx
  4b30f8:	29 c1                	sub    ecx,eax
  4b30fa:	89 c8                	mov    eax,ecx
  4b30fc:	89 c2                	mov    edx,eax
  4b30fe:	c1 e2 04             	shl    edx,0x4
  4b3101:	8d 04 02             	lea    eax,[rdx+rax*1]
  4b3104:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4b3107:	f7 5d ec             	neg    DWORD PTR [rbp-0x14]
  4b310a:	48 83 45 f0 01       	add    QWORD PTR [rbp-0x10],0x1
  4b310f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b3113:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4b3116:	84 c0                	test   al,al
  4b3118:	0f 95 c0             	setne  al
  4b311b:	84 c0                	test   al,al
  4b311d:	75 ae                	jne    0x4b30cd
  4b311f:	e9 87 00 00 00       	jmp    0x4b31ab
  4b3124:	48 8b 95 d0 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x130]
  4b312b:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  4b3132:	48 89 d6             	mov    rsi,rdx
  4b3135:	48 89 c7             	mov    rdi,rax
  4b3138:	e8 ab 82 f9 ff       	call   0x44b3e8
  4b313d:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  4b3144:	48 89 c7             	mov    rdi,rax
  4b3147:	e8 d0 1b ab 00       	call   0xf64d1c
  4b314c:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  4b3153:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4b3157:	eb 42                	jmp    0x4b319b
  4b3159:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  4b315d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b3161:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4b3164:	0f be c0             	movsx  eax,al
  4b3167:	0f af 45 fc          	imul   eax,DWORD PTR [rbp-0x4]
  4b316b:	89 c2                	mov    edx,eax
  4b316d:	03 55 ec             	add    edx,DWORD PTR [rbp-0x14]
  4b3170:	81 fa 0b 00 00 80    	cmp    edx,0x8000000b
  4b3176:	0f 93 c0             	setae  al
  4b3179:	0f b6 c0             	movzx  eax,al
  4b317c:	69 c0 0b 00 00 80    	imul   eax,eax,0x8000000b
  4b3182:	89 d1                	mov    ecx,edx
  4b3184:	29 c1                	sub    ecx,eax
  4b3186:	89 c8                	mov    eax,ecx
  4b3188:	89 c2                	mov    edx,eax
  4b318a:	c1 e2 04             	shl    edx,0x4
  4b318d:	8d 04 02             	lea    eax,[rdx+rax*1]
  4b3190:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4b3193:	f7 5d ec             	neg    DWORD PTR [rbp-0x14]
  4b3196:	48 83 45 f0 01       	add    QWORD PTR [rbp-0x10],0x1
  4b319b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b319f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4b31a2:	84 c0                	test   al,al
  4b31a4:	0f 95 c0             	setne  al
  4b31a7:	84 c0                	test   al,al
  4b31a9:	75 ae                	jne    0x4b3159
  4b31ab:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4b31ae:	35 78 56 34 12       	xor    eax,0x12345678
  4b31b3:	eb 05                	jmp    0x4b31ba
  4b31b5:	b8 00 00 00 00       	mov    eax,0x0
  4b31ba:	c9                   	leave
  4b31bb:	c3                   	ret
