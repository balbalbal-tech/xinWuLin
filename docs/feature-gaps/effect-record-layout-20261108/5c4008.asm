Static verified ELF disassembly; nearest-symbol annotations removed.

  5c4008:	55                   	push   rbp
  5c4009:	48 89 e5             	mov    rbp,rsp
  5c400c:	41 55                	push   r13
  5c400e:	41 54                	push   r12
  5c4010:	53                   	push   rbx
  5c4011:	48 81 ec 48 01 00 00 	sub    rsp,0x148
  5c4018:	48 89 bd e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],rdi
  5c401f:	89 b5 e4 fe ff ff    	mov    DWORD PTR [rbp-0x11c],esi
  5c4025:	48 89 95 d8 fe ff ff 	mov    QWORD PTR [rbp-0x128],rdx
  5c402c:	48 89 8d d0 fe ff ff 	mov    QWORD PTR [rbp-0x130],rcx
  5c4033:	44 89 85 cc fe ff ff 	mov    DWORD PTR [rbp-0x134],r8d
  5c403a:	44 89 8d c8 fe ff ff 	mov    DWORD PTR [rbp-0x138],r9d
  5c4041:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  5c4048:	b9 00 00 00 00       	mov    ecx,0x0
  5c404d:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  5c4050:	be 02 00 00 00       	mov    esi,0x2
  5c4055:	48 89 c7             	mov    rdi,rax
  5c4058:	e8 4f 2f 01 00       	call   5d6fac
  5c405d:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5c4061:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5c4068:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c406e:	83 f8 05             	cmp    eax,0x5
  5c4071:	75 07                	jne    5c407a
  5c4073:	bb 14 00 00 00       	mov    ebx,0x14
  5c4078:	eb 05                	jmp    5c407f
  5c407a:	bb 05 00 00 00       	mov    ebx,0x5
  5c407f:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  5c4086:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c4089:	48 83 c0 10          	add    rax,0x10
  5c408d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c4090:	48 8b 95 d8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x128]
  5c4097:	be 00 00 00 00       	mov    esi,0x0
  5c409c:	48 89 d7             	mov    rdi,rdx
  5c409f:	ff d0                	call   rax
  5c40a1:	48 8b 95 e8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x118]
  5c40a8:	0f b7 92 d6 00 00 00 	movzx  edx,WORD PTR [rdx+0xd6]
  5c40af:	44 0f bf ca          	movsx  r9d,dx
  5c40b3:	44 8b 85 c8 fe ff ff 	mov    r8d,DWORD PTR [rbp-0x138]
  5c40ba:	8b 8d cc fe ff ff    	mov    ecx,DWORD PTR [rbp-0x134]
  5c40c0:	8b 95 e4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x11c]
  5c40c6:	48 8b 75 c0          	mov    rsi,QWORD PTR [rbp-0x40]
  5c40ca:	48 8b bd d0 fe ff ff 	mov    rdi,QWORD PTR [rbp-0x130]
  5c40d1:	c7 44 24 18 02 00 00 	mov    DWORD PTR [rsp+0x18],0x2
  5c40d8:	00 
  5c40d9:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  5c40dd:	8b 5d 10             	mov    ebx,DWORD PTR [rbp+0x10]
  5c40e0:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  5c40e4:	89 04 24             	mov    DWORD PTR [rsp],eax
  5c40e7:	e8 84 15 ff ff       	call   5b5670
  5c40ec:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  5c40f3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c40f6:	48 83 c0 10          	add    rax,0x10
  5c40fa:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c40fd:	48 8b 95 d8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x128]
  5c4104:	be 04 00 00 00       	mov    esi,0x4
  5c4109:	48 89 d7             	mov    rdi,rdx
  5c410c:	ff d0                	call   rax
  5c410e:	83 f8 10             	cmp    eax,0x10
  5c4111:	0f 95 c0             	setne  al
  5c4114:	84 c0                	test   al,al
  5c4116:	74 07                	je     5c411f
  5c4118:	c7 45 18 00 00 00 00 	mov    DWORD PTR [rbp+0x18],0x0
  5c411f:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  5c4126:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c4129:	48 83 c0 10          	add    rax,0x10
  5c412d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c4130:	48 8b 95 d8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x128]
  5c4137:	be 00 00 00 00       	mov    esi,0x0
  5c413c:	48 89 d7             	mov    rdi,rdx
  5c413f:	ff d0                	call   rax
  5c4141:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  5c4144:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  5c414b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c414e:	48 83 c0 10          	add    rax,0x10
  5c4152:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c4155:	48 8b 95 d8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x128]
  5c415c:	be 06 00 00 00       	mov    esi,0x6
  5c4161:	48 89 d7             	mov    rdi,rdx
  5c4164:	ff d0                	call   rax
  5c4166:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5c4169:	c6 45 d3 00          	mov    BYTE PTR [rbp-0x2d],0x0
  5c416d:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  5c4174:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  5c417b:	e9 8c 06 00 00       	jmp    5c480c
  5c4180:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c4183:	48 63 d0             	movsxd rdx,eax
  5c4186:	48 89 d0             	mov    rax,rdx
  5c4189:	48 c1 e0 03          	shl    rax,0x3
  5c418d:	48 01 d0             	add    rax,rdx
  5c4190:	48 c1 e0 03          	shl    rax,0x3
  5c4194:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c4198:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c419b:	3d 42 02 00 00       	cmp    eax,0x242
  5c41a0:	75 38                	jne    5c41da
  5c41a2:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c41a5:	48 63 d0             	movsxd rdx,eax
  5c41a8:	48 89 d0             	mov    rax,rdx
  5c41ab:	48 c1 e0 03          	shl    rax,0x3
  5c41af:	48 01 d0             	add    rax,rdx
  5c41b2:	48 c1 e0 03          	shl    rax,0x3
  5c41b6:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c41ba:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  5c41bd:	89 c7                	mov    edi,eax
  5c41bf:	e8 3c 08 f1 ff       	call   4d4a00
  5c41c4:	85 c0                	test   eax,eax
  5c41c6:	0f 94 c0             	sete   al
  5c41c9:	84 c0                	test   al,al
  5c41cb:	0f 85 51 06 00 00    	jne    5c4822
  5c41d1:	c6 45 d3 01          	mov    BYTE PTR [rbp-0x2d],0x1
  5c41d5:	e9 2e 06 00 00       	jmp    5c4808
  5c41da:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c41dd:	48 63 d0             	movsxd rdx,eax
  5c41e0:	48 89 d0             	mov    rax,rdx
  5c41e3:	48 c1 e0 03          	shl    rax,0x3
  5c41e7:	48 01 d0             	add    rax,rdx
  5c41ea:	48 c1 e0 03          	shl    rax,0x3
  5c41ee:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c41f2:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c41f5:	3d 43 02 00 00       	cmp    eax,0x243
  5c41fa:	0f 85 b9 00 00 00    	jne    5c42b9
  5c4200:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5c4207:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c420d:	be 9b 00 00 00       	mov    esi,0x9b
  5c4212:	48 89 c7             	mov    rdi,rax
  5c4215:	e8 20 06 f1 ff       	call   4d483a
  5c421a:	83 f8 06             	cmp    eax,0x6
  5c421d:	0f 95 c0             	setne  al
  5c4220:	84 c0                	test   al,al
  5c4222:	74 21                	je     5c4245
  5c4224:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c4227:	48 63 d0             	movsxd rdx,eax
  5c422a:	48 89 d0             	mov    rax,rdx
  5c422d:	48 c1 e0 03          	shl    rax,0x3
  5c4231:	48 01 d0             	add    rax,rdx
  5c4234:	48 c1 e0 03          	shl    rax,0x3
  5c4238:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c423c:	c7 40 40 64 00 00 00 	mov    DWORD PTR [rax+0x40],0x64
  5c4243:	eb 74                	jmp    5c42b9
  5c4245:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c4248:	48 63 d0             	movsxd rdx,eax
  5c424b:	48 89 d0             	mov    rax,rdx
  5c424e:	48 c1 e0 03          	shl    rax,0x3
  5c4252:	48 01 d0             	add    rax,rdx
  5c4255:	48 c1 e0 03          	shl    rax,0x3
  5c4259:	48 89 c3             	mov    rbx,rax
  5c425c:	48 03 5d c0          	add    rbx,QWORD PTR [rbp-0x40]
  5c4260:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c4263:	48 63 d0             	movsxd rdx,eax
  5c4266:	48 89 d0             	mov    rax,rdx
  5c4269:	48 c1 e0 03          	shl    rax,0x3
  5c426d:	48 01 d0             	add    rax,rdx
  5c4270:	48 c1 e0 03          	shl    rax,0x3
  5c4274:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c4278:	44 8b 60 44          	mov    r12d,DWORD PTR [rax+0x44]
  5c427c:	48 8b 85 d0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x130]
  5c4283:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c4289:	be 19 01 00 00       	mov    esi,0x119
  5c428e:	48 89 c7             	mov    rdi,rax
  5c4291:	e8 a4 05 f1 ff       	call   4d483a
  5c4296:	83 c0 64             	add    eax,0x64
  5c4299:	44 89 e1             	mov    ecx,r12d
  5c429c:	0f af c8             	imul   ecx,eax
  5c429f:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c42a4:	89 c8                	mov    eax,ecx
  5c42a6:	f7 ea                	imul   edx
  5c42a8:	c1 fa 05             	sar    edx,0x5
  5c42ab:	89 c8                	mov    eax,ecx
  5c42ad:	c1 f8 1f             	sar    eax,0x1f
  5c42b0:	89 d1                	mov    ecx,edx
  5c42b2:	29 c1                	sub    ecx,eax
  5c42b4:	89 c8                	mov    eax,ecx
  5c42b6:	89 43 44             	mov    DWORD PTR [rbx+0x44],eax
  5c42b9:	0f b6 45 d3          	movzx  eax,BYTE PTR [rbp-0x2d]
  5c42bd:	83 f0 01             	xor    eax,0x1
  5c42c0:	84 c0                	test   al,al
  5c42c2:	74 2f                	je     5c42f3
  5c42c4:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c42c7:	48 63 d0             	movsxd rdx,eax
  5c42ca:	48 89 d0             	mov    rax,rdx
  5c42cd:	48 c1 e0 03          	shl    rax,0x3
  5c42d1:	48 01 d0             	add    rax,rdx
  5c42d4:	48 c1 e0 03          	shl    rax,0x3
  5c42d8:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c42dc:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  5c42df:	89 c7                	mov    edi,eax
  5c42e1:	e8 1a 07 f1 ff       	call   4d4a00
  5c42e6:	85 c0                	test   eax,eax
  5c42e8:	0f 94 c0             	sete   al
  5c42eb:	84 c0                	test   al,al
  5c42ed:	0f 85 0e 05 00 00    	jne    5c4801
  5c42f3:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5c42fa:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c4300:	83 f8 03             	cmp    eax,0x3
  5c4303:	75 26                	jne    5c432b
  5c4305:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c4308:	48 63 d0             	movsxd rdx,eax
  5c430b:	48 89 d0             	mov    rax,rdx
  5c430e:	48 c1 e0 03          	shl    rax,0x3
  5c4312:	48 01 d0             	add    rax,rdx
  5c4315:	48 c1 e0 03          	shl    rax,0x3
  5c4319:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c431d:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c4320:	3d 49 02 00 00       	cmp    eax,0x249
  5c4325:	0f 85 d9 04 00 00    	jne    5c4804
  5c432b:	48 8b 45 20          	mov    rax,QWORD PTR [rbp+0x20]
  5c432f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  5c4332:	83 f0 01             	xor    eax,0x1
  5c4335:	84 c0                	test   al,al
  5c4337:	0f 84 53 01 00 00    	je     5c4490
  5c433d:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5c4344:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c434a:	be 5f 01 00 00       	mov    esi,0x15f
  5c434f:	48 89 c7             	mov    rdi,rax
  5c4352:	e8 e3 04 f1 ff       	call   4d483a
  5c4357:	85 c0                	test   eax,eax
  5c4359:	0f 8e b7 00 00 00    	jle    5c4416
  5c435f:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  5c4363:	0f 88 ad 00 00 00    	js     5c4416
  5c4369:	83 7d cc 07          	cmp    DWORD PTR [rbp-0x34],0x7
  5c436d:	0f 8f a3 00 00 00    	jg     5c4416
  5c4373:	83 7d cc 03          	cmp    DWORD PTR [rbp-0x34],0x3
  5c4377:	0f 84 99 00 00 00    	je     5c4416
  5c437d:	83 7d cc 07          	cmp    DWORD PTR [rbp-0x34],0x7
  5c4381:	0f 84 8f 00 00 00    	je     5c4416
  5c4387:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c438a:	48 63 d0             	movsxd rdx,eax
  5c438d:	48 89 d0             	mov    rax,rdx
  5c4390:	48 c1 e0 03          	shl    rax,0x3
  5c4394:	48 01 d0             	add    rax,rdx
  5c4397:	48 c1 e0 03          	shl    rax,0x3
  5c439b:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c439f:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c43a2:	3d 49 02 00 00       	cmp    eax,0x249
  5c43a7:	74 6d                	je     5c4416
  5c43a9:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c43ac:	48 63 d0             	movsxd rdx,eax
  5c43af:	48 89 d0             	mov    rax,rdx
  5c43b2:	48 c1 e0 03          	shl    rax,0x3
  5c43b6:	48 01 d0             	add    rax,rdx
  5c43b9:	48 c1 e0 03          	shl    rax,0x3
  5c43bd:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c43c1:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c43c4:	3d 72 02 00 00       	cmp    eax,0x272
  5c43c9:	74 4b                	je     5c4416
  5c43cb:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c43ce:	48 63 d0             	movsxd rdx,eax
  5c43d1:	48 89 d0             	mov    rax,rdx
  5c43d4:	48 c1 e0 03          	shl    rax,0x3
  5c43d8:	48 01 d0             	add    rax,rdx
  5c43db:	48 c1 e0 03          	shl    rax,0x3
  5c43df:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c43e3:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c43e6:	3d 73 02 00 00       	cmp    eax,0x273
  5c43eb:	74 29                	je     5c4416
  5c43ed:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c43f0:	48 63 d0             	movsxd rdx,eax
  5c43f3:	48 89 d0             	mov    rax,rdx
  5c43f6:	48 c1 e0 03          	shl    rax,0x3
  5c43fa:	48 01 d0             	add    rax,rdx
  5c43fd:	48 c1 e0 03          	shl    rax,0x3
  5c4401:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c4405:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c4408:	3d 57 02 00 00       	cmp    eax,0x257
  5c440d:	74 07                	je     5c4416
  5c440f:	b8 01 00 00 00       	mov    eax,0x1
  5c4414:	eb 05                	jmp    5c441b
  5c4416:	b8 00 00 00 00       	mov    eax,0x0
  5c441b:	84 c0                	test   al,al
  5c441d:	0f 84 f9 00 00 00    	je     5c451c
  5c4423:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5c442a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c4430:	b9 01 00 00 00       	mov    ecx,0x1
  5c4435:	ba ff ff ff ff       	mov    edx,0xffffffff
  5c443a:	be 5f 01 00 00       	mov    esi,0x15f
  5c443f:	48 89 c7             	mov    rdi,rax
  5c4442:	e8 99 67 04 00       	call   60abe0
  5c4447:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5c444e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c4454:	be 5f 01 00 00       	mov    esi,0x15f
  5c4459:	48 89 c7             	mov    rdi,rax
  5c445c:	e8 d9 03 f1 ff       	call   4d483a
  5c4461:	85 c0                	test   eax,eax
  5c4463:	0f 9e c0             	setle  al
  5c4466:	84 c0                	test   al,al
  5c4468:	74 1a                	je     5c4484
  5c446a:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5c4471:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c4477:	be 57 01 00 00       	mov    esi,0x157
  5c447c:	48 89 c7             	mov    rdi,rax
  5c447f:	e8 10 a3 04 00       	call   60e794
  5c4484:	48 8b 45 20          	mov    rax,QWORD PTR [rbp+0x20]
  5c4488:	c6 00 01             	mov    BYTE PTR [rax],0x1
  5c448b:	e9 78 03 00 00       	jmp    5c4808
  5c4490:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c4493:	48 63 d0             	movsxd rdx,eax
  5c4496:	48 89 d0             	mov    rax,rdx
  5c4499:	48 c1 e0 03          	shl    rax,0x3
  5c449d:	48 01 d0             	add    rax,rdx
  5c44a0:	48 c1 e0 03          	shl    rax,0x3
  5c44a4:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c44a8:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c44ab:	3d 49 02 00 00       	cmp    eax,0x249
  5c44b0:	74 6a                	je     5c451c
  5c44b2:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c44b5:	48 63 d0             	movsxd rdx,eax
  5c44b8:	48 89 d0             	mov    rax,rdx
  5c44bb:	48 c1 e0 03          	shl    rax,0x3
  5c44bf:	48 01 d0             	add    rax,rdx
  5c44c2:	48 c1 e0 03          	shl    rax,0x3
  5c44c6:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c44ca:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c44cd:	3d 72 02 00 00       	cmp    eax,0x272
  5c44d2:	74 48                	je     5c451c
  5c44d4:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c44d7:	48 63 d0             	movsxd rdx,eax
  5c44da:	48 89 d0             	mov    rax,rdx
  5c44dd:	48 c1 e0 03          	shl    rax,0x3
  5c44e1:	48 01 d0             	add    rax,rdx
  5c44e4:	48 c1 e0 03          	shl    rax,0x3
  5c44e8:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c44ec:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c44ef:	3d 73 02 00 00       	cmp    eax,0x273
  5c44f4:	74 26                	je     5c451c
  5c44f6:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c44f9:	48 63 d0             	movsxd rdx,eax
  5c44fc:	48 89 d0             	mov    rax,rdx
  5c44ff:	48 c1 e0 03          	shl    rax,0x3
  5c4503:	48 01 d0             	add    rax,rdx
  5c4506:	48 c1 e0 03          	shl    rax,0x3
  5c450a:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c450e:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c4511:	3d 57 02 00 00       	cmp    eax,0x257
  5c4516:	0f 85 eb 02 00 00    	jne    5c4807
  5c451c:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5c451f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c4522:	48 63 d0             	movsxd rdx,eax
  5c4525:	48 89 d0             	mov    rax,rdx
  5c4528:	48 c1 e0 03          	shl    rax,0x3
  5c452c:	48 01 d0             	add    rax,rdx
  5c452f:	48 c1 e0 03          	shl    rax,0x3
  5c4533:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c4537:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c453a:	89 c2                	mov    edx,eax
  5c453c:	48 63 c1             	movsxd rax,ecx
  5c453f:	66 89 94 c5 f0 fe ff 	mov    WORD PTR [rbp+rax*8-0x110],dx
  5c4546:	ff 
  5c4547:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5c454e:	48 05 50 0b 00 00    	add    rax,0xb50
  5c4554:	48 89 c7             	mov    rdi,rax
  5c4557:	e8 38 3c 01 00       	call   5d8194
  5c455c:	83 f0 01             	xor    eax,0x1
  5c455f:	84 c0                	test   al,al
  5c4561:	0f 84 e5 00 00 00    	je     5c464c
  5c4567:	48 8b 85 d0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x130]
  5c456e:	48 89 c7             	mov    rdi,rax
  5c4571:	e8 54 59 ef ff       	call   4b9eca
  5c4576:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  5c4579:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  5c457c:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  5c457f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c4582:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  5c4585:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5c458c:	48 8d 90 50 0b 00 00 	lea    rdx,[rax+0xb50]
  5c4593:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  5c4597:	48 89 c6             	mov    rsi,rax
  5c459a:	48 89 d7             	mov    rdi,rdx
  5c459d:	e8 0c 3c 01 00       	call   5d81ae
  5c45a2:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  5c45a6:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5c45ad:	48 05 50 0b 00 00    	add    rax,0xb50
  5c45b3:	48 89 c7             	mov    rdi,rax
  5c45b6:	e8 19 3c 01 00       	call   5d81d4
  5c45bb:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5c45bf:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  5c45c3:	48 8d 45 90          	lea    rax,[rbp-0x70]
  5c45c7:	48 89 d6             	mov    rsi,rdx
  5c45ca:	48 89 c7             	mov    rdi,rax
  5c45cd:	e8 1c 3c 01 00       	call   5d81ee
  5c45d2:	84 c0                	test   al,al
  5c45d4:	74 76                	je     5c464c
  5c45d6:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c45d9:	48 63 d0             	movsxd rdx,eax
  5c45dc:	48 89 d0             	mov    rax,rdx
  5c45df:	48 c1 e0 03          	shl    rax,0x3
  5c45e3:	48 01 d0             	add    rax,rdx
  5c45e6:	48 c1 e0 03          	shl    rax,0x3
  5c45ea:	48 89 c3             	mov    rbx,rax
  5c45ed:	48 03 5d c0          	add    rbx,QWORD PTR [rbp-0x40]
  5c45f1:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c45f4:	48 63 d0             	movsxd rdx,eax
  5c45f7:	48 89 d0             	mov    rax,rdx
  5c45fa:	48 c1 e0 03          	shl    rax,0x3
  5c45fe:	48 01 d0             	add    rax,rdx
  5c4601:	48 c1 e0 03          	shl    rax,0x3
  5c4605:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c4609:	44 8b 60 44          	mov    r12d,DWORD PTR [rax+0x44]
  5c460d:	48 8d 45 90          	lea    rax,[rbp-0x70]
  5c4611:	48 89 c7             	mov    rdi,rax
  5c4614:	e8 f7 3b 01 00       	call   5d8210
  5c4619:	44 8b 68 0c          	mov    r13d,DWORD PTR [rax+0xc]
  5c461d:	48 8d 45 90          	lea    rax,[rbp-0x70]
  5c4621:	48 89 c7             	mov    rdi,rax
  5c4624:	e8 e7 3b 01 00       	call   5d8210
  5c4629:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  5c462c:	41 0f af c5          	imul   eax,r13d
  5c4630:	41 8d 04 04          	lea    eax,[r12+rax*1]
  5c4634:	89 43 44             	mov    DWORD PTR [rbx+0x44],eax
  5c4637:	48 8d 45 90          	lea    rax,[rbp-0x70]
  5c463b:	48 89 c7             	mov    rdi,rax
  5c463e:	e8 cd 3b 01 00       	call   5d8210
  5c4643:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  5c4646:	83 c2 01             	add    edx,0x1
  5c4649:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  5c464c:	83 7d 18 00          	cmp    DWORD PTR [rbp+0x18],0x0
  5c4650:	74 4c                	je     5c469e
  5c4652:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5c4655:	48 98                	cdqe
  5c4657:	0f b7 84 c5 f0 fe ff 	movzx  eax,WORD PTR [rbp+rax*8-0x110]
  5c465e:	ff 
  5c465f:	66 3d 5c 02          	cmp    ax,0x25c
  5c4663:	74 39                	je     5c469e
  5c4665:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5c4668:	48 98                	cdqe
  5c466a:	0f b7 84 c5 f0 fe ff 	movzx  eax,WORD PTR [rbp+rax*8-0x110]
  5c4671:	ff 
  5c4672:	66 3d 5d 02          	cmp    ax,0x25d
  5c4676:	74 26                	je     5c469e
  5c4678:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5c467b:	48 98                	cdqe
  5c467d:	0f b7 84 c5 f0 fe ff 	movzx  eax,WORD PTR [rbp+rax*8-0x110]
  5c4684:	ff 
  5c4685:	66 3d 5e 02          	cmp    ax,0x25e
  5c4689:	74 13                	je     5c469e
  5c468b:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5c468e:	48 98                	cdqe
  5c4690:	0f b7 84 c5 f0 fe ff 	movzx  eax,WORD PTR [rbp+rax*8-0x110]
  5c4697:	ff 
  5c4698:	66 3d 7e 02          	cmp    ax,0x27e
  5c469c:	75 2a                	jne    5c46c8
  5c469e:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5c46a1:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c46a4:	48 63 d0             	movsxd rdx,eax
  5c46a7:	48 89 d0             	mov    rax,rdx
  5c46aa:	48 c1 e0 03          	shl    rax,0x3
  5c46ae:	48 01 d0             	add    rax,rdx
  5c46b1:	48 c1 e0 03          	shl    rax,0x3
  5c46b5:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c46b9:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  5c46bc:	48 63 c1             	movsxd rax,ecx
  5c46bf:	89 94 c5 f4 fe ff ff 	mov    DWORD PTR [rbp+rax*8-0x10c],edx
  5c46c6:	eb 48                	jmp    5c4710
  5c46c8:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  5c46cb:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c46ce:	48 63 d0             	movsxd rdx,eax
  5c46d1:	48 89 d0             	mov    rax,rdx
  5c46d4:	48 c1 e0 03          	shl    rax,0x3
  5c46d8:	48 01 d0             	add    rax,rdx
  5c46db:	48 c1 e0 03          	shl    rax,0x3
  5c46df:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  5c46e3:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  5c46e6:	b8 64 00 00 00       	mov    eax,0x64
  5c46eb:	2b 45 18             	sub    eax,DWORD PTR [rbp+0x18]
  5c46ee:	89 d1                	mov    ecx,edx
  5c46f0:	0f af c8             	imul   ecx,eax
  5c46f3:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c46f8:	89 c8                	mov    eax,ecx
  5c46fa:	f7 ea                	imul   edx
  5c46fc:	c1 fa 05             	sar    edx,0x5
  5c46ff:	89 c8                	mov    eax,ecx
  5c4701:	c1 f8 1f             	sar    eax,0x1f
  5c4704:	29 c2                	sub    edx,eax
  5c4706:	48 63 c3             	movsxd rax,ebx
  5c4709:	89 94 c5 f4 fe ff ff 	mov    DWORD PTR [rbp+rax*8-0x10c],edx
  5c4710:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5c4713:	48 98                	cdqe
  5c4715:	0f b7 84 c5 f0 fe ff 	movzx  eax,WORD PTR [rbp+rax*8-0x110]
  5c471c:	ff 
  5c471d:	66 3d 43 02          	cmp    ax,0x243
  5c4721:	75 62                	jne    5c4785
  5c4723:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  5c4726:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5c4729:	48 98                	cdqe
  5c472b:	44 8b a4 c5 f4 fe ff 	mov    r12d,DWORD PTR [rbp+rax*8-0x10c]
  5c4732:	ff 
  5c4733:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5c4736:	48 98                	cdqe
  5c4738:	44 8b ac c5 f4 fe ff 	mov    r13d,DWORD PTR [rbp+rax*8-0x10c]
  5c473f:	ff 
  5c4740:	48 8b 85 d0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x130]
  5c4747:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c474d:	be eb 00 00 00       	mov    esi,0xeb
  5c4752:	48 89 c7             	mov    rdi,rax
  5c4755:	e8 e0 00 f1 ff       	call   4d483a
  5c475a:	44 89 e9             	mov    ecx,r13d
  5c475d:	0f af c8             	imul   ecx,eax
  5c4760:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c4765:	89 c8                	mov    eax,ecx
  5c4767:	f7 ea                	imul   edx
  5c4769:	c1 fa 05             	sar    edx,0x5
  5c476c:	89 c8                	mov    eax,ecx
  5c476e:	c1 f8 1f             	sar    eax,0x1f
  5c4771:	89 d1                	mov    ecx,edx
  5c4773:	29 c1                	sub    ecx,eax
  5c4775:	89 c8                	mov    eax,ecx
  5c4777:	41 8d 14 04          	lea    edx,[r12+rax*1]
  5c477b:	48 63 c3             	movsxd rax,ebx
  5c477e:	89 94 c5 f4 fe ff ff 	mov    DWORD PTR [rbp+rax*8-0x10c],edx
  5c4785:	c7 45 ac 00 00 00 00 	mov    DWORD PTR [rbp-0x54],0x0
  5c478c:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5c478f:	48 8d 85 f0 fe ff ff 	lea    rax,[rbp-0x110]
  5c4796:	48 63 d2             	movsxd rdx,edx
  5c4799:	48 c1 e2 03          	shl    rdx,0x3
  5c479d:	48 01 d0             	add    rax,rdx
  5c47a0:	48 8d 58 04          	lea    rbx,[rax+0x4]
  5c47a4:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5c47a7:	48 98                	cdqe
  5c47a9:	0f b7 84 c5 f0 fe ff 	movzx  eax,WORD PTR [rbp+rax*8-0x110]
  5c47b0:	ff 
  5c47b1:	98                   	cwde
  5c47b2:	48 8b bd d0 fe ff ff 	mov    rdi,QWORD PTR [rbp-0x130]
  5c47b9:	48 8d 75 ac          	lea    rsi,[rbp-0x54]
  5c47bd:	48 8b 95 e8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x118]
  5c47c4:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c47cb:	00 
  5c47cc:	48 8b 8d d8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x128]
  5c47d3:	48 89 0c 24          	mov    QWORD PTR [rsp],rcx
  5c47d7:	49 89 f9             	mov    r9,rdi
  5c47da:	49 89 f0             	mov    r8,rsi
  5c47dd:	48 89 d9             	mov    rcx,rbx
  5c47e0:	89 c6                	mov    esi,eax
  5c47e2:	48 8b 05 ff 81 8c 01 	mov    rax,QWORD PTR [rip+0x18c81ff]        # 1e8c9e8
  5c47e9:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c47ed:	e8 30 c7 14 00       	call   710f22
  5c47f2:	85 c0                	test   eax,eax
  5c47f4:	0f 95 c0             	setne  al
  5c47f7:	84 c0                	test   al,al
  5c47f9:	74 0d                	je     5c4808
  5c47fb:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  5c47ff:	eb 07                	jmp    5c4808
  5c4801:	90                   	nop
  5c4802:	eb 04                	jmp    5c4808
  5c4804:	90                   	nop
  5c4805:	eb 01                	jmp    5c4808
  5c4807:	90                   	nop
  5c4808:	83 45 d8 01          	add    DWORD PTR [rbp-0x28],0x1
  5c480c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c480f:	3b 85 e4 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x11c]
  5c4815:	0f 9c c0             	setl   al
  5c4818:	84 c0                	test   al,al
  5c481a:	0f 85 60 f9 ff ff    	jne    5c4180
  5c4820:	eb 01                	jmp    5c4823
  5c4822:	90                   	nop
  5c4823:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  5c4827:	74 73                	je     5c489c
  5c4829:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  5c4830:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c4833:	48 83 c0 10          	add    rax,0x10
  5c4837:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c483a:	48 8b 95 d8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x128]
  5c4841:	be 00 00 00 00       	mov    esi,0x0
  5c4846:	48 89 d7             	mov    rdi,rdx
  5c4849:	ff d0                	call   rax
  5c484b:	89 c3                	mov    ebx,eax
  5c484d:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5c4854:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5c4857:	48 8d 95 f0 fe ff ff 	lea    rdx,[rbp-0x110]
  5c485e:	c7 44 24 18 01 00 00 	mov    DWORD PTR [rsp+0x18],0x1
  5c4865:	00 
  5c4866:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5c486d:	00 
  5c486e:	48 8b b5 d0 fe ff ff 	mov    rsi,QWORD PTR [rbp-0x130]
  5c4875:	48 89 74 24 08       	mov    QWORD PTR [rsp+0x8],rsi
  5c487a:	8b 75 10             	mov    esi,DWORD PTR [rbp+0x10]
  5c487d:	89 34 24             	mov    DWORD PTR [rsp],esi
  5c4880:	41 b9 00 00 00 00    	mov    r9d,0x0
  5c4886:	41 89 d8             	mov    r8d,ebx
  5c4889:	48 89 c6             	mov    rsi,rax
  5c488c:	48 8b 05 55 81 8c 01 	mov    rax,QWORD PTR [rip+0x18c8155]        # 1e8c9e8
  5c4893:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c4897:	e8 12 b0 14 00       	call   70f8ae
  5c489c:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  5c48a0:	75 54                	jne    5c48f6
  5c48a2:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5c48a9:	48 89 c7             	mov    rdi,rax
  5c48ac:	e8 3d 56 ef ff       	call   4b9eee
  5c48b1:	85 c0                	test   eax,eax
  5c48b3:	74 07                	je     5c48bc
  5c48b5:	b8 08 00 00 00       	mov    eax,0x8
  5c48ba:	eb 05                	jmp    5c48c1
  5c48bc:	b8 09 00 00 00       	mov    eax,0x9
  5c48c1:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5c48c4:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5c48c7:	48 89 c2             	mov    rdx,rax
  5c48ca:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5c48d1:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5c48d8:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c48de:	41 b8 00 00 00 00    	mov    r8d,0x0
  5c48e4:	b9 00 00 00 00       	mov    ecx,0x0
  5c48e9:	be 0c 00 00 00       	mov    esi,0xc
  5c48ee:	48 89 c7             	mov    rdi,rax
  5c48f1:	e8 ba 68 fe ff       	call   5ab1b0
  5c48f6:	48 81 c4 48 01 00 00 	add    rsp,0x148
  5c48fd:	5b                   	pop    rbx
  5c48fe:	41 5c                	pop    r12
  5c4900:	41 5d                	pop    r13
  5c4902:	c9                   	leave
  5c4903:	c3                   	ret
