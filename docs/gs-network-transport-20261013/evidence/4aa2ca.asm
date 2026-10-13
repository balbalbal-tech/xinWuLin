Disassembly of section .text:

00000000004aa2ca:
  4aa2ca:	55                   	push   rbp
  4aa2cb:	48 89 e5             	mov    rbp,rsp
  4aa2ce:	48 83 ec 40          	sub    rsp,0x40
  4aa2d2:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4aa2d6:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  4aa2d9:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  4aa2dd:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  4aa2e0:	44 89 45 d0          	mov    DWORD PTR [rbp-0x30],r8d
  4aa2e4:	44 89 4d cc          	mov    DWORD PTR [rbp-0x34],r9d
  4aa2e8:	c7 45 f0 00 00 00 00 	mov    DWORD PTR [rbp-0x10],0x0
  4aa2ef:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  4aa2f6:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  4aa2fd:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  4aa304:	83 7d e4 ff          	cmp    DWORD PTR [rbp-0x1c],0xffffffff
  4aa308:	0f 84 a6 01 00 00    	je     4aa4b4
  4aa30e:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  4aa313:	0f 84 9b 01 00 00    	je     4aa4b4
  4aa319:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  4aa31d:	0f 84 91 01 00 00    	je     4aa4b4
  4aa323:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  4aa326:	85 c0                	test   eax,eax
  4aa328:	0f 84 86 01 00 00    	je     4aa4b4
  4aa32e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa332:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  4aa336:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  4aa339:	48 89 48 40          	mov    QWORD PTR [rax+0x40],rcx
  4aa33d:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  4aa341:	48 89 50 48          	mov    QWORD PTR [rax+0x48],rdx
  4aa345:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa349:	48 c7 40 30 ff ff ff 	mov    QWORD PTR [rax+0x30],0xffffffffffffffff
  4aa350:	ff 
  4aa351:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa355:	48 c7 40 38 ff ff ff 	mov    QWORD PTR [rax+0x38],0xffffffffffffffff
  4aa35c:	ff 
  4aa35d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa361:	c7 40 70 00 00 00 00 	mov    DWORD PTR [rax+0x70],0x0
  4aa368:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa36c:	c7 40 74 00 00 00 00 	mov    DWORD PTR [rax+0x74],0x0
  4aa373:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa377:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  4aa37a:	89 50 78             	mov    DWORD PTR [rax+0x78],edx
  4aa37d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa381:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  4aa384:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  4aa387:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa38b:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  4aa38e:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  4aa391:	89 ce                	mov    esi,ecx
  4aa393:	48 89 c7             	mov    rdi,rax
  4aa396:	e8 6f 18 00 00       	call   4abc0a
  4aa39b:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4aa39e:	89 c7                	mov    edi,eax
  4aa3a0:	e8 31 cc ff ff       	call   4a6fd6
  4aa3a5:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  4aa3a8:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  4aa3ac:	0f 84 02 01 00 00    	je     4aa4b4
  4aa3b2:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  4aa3b5:	89 c7                	mov    edi,eax
  4aa3b7:	e8 8c 8a ff ff       	call   4a2e48
  4aa3bc:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4aa3c0:	48 89 42 58          	mov    QWORD PTR [rdx+0x58],rax
  4aa3c4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa3c8:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4aa3cc:	48 85 c0             	test   rax,rax
  4aa3cf:	0f 84 df 00 00 00    	je     4aa4b4
  4aa3d5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa3d9:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4aa3dd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa3e0:	48 83 c0 20          	add    rax,0x20
  4aa3e4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa3e7:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4aa3eb:	48 8b 52 58          	mov    rdx,QWORD PTR [rdx+0x58]
  4aa3ef:	48 89 d7             	mov    rdi,rdx
  4aa3f2:	ff d0                	call   rax
  4aa3f4:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4aa3f8:	89 42 60             	mov    DWORD PTR [rdx+0x60],eax
  4aa3fb:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa3ff:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4aa403:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa406:	48 83 c0 18          	add    rax,0x18
  4aa40a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa40d:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4aa411:	48 8b 52 58          	mov    rdx,QWORD PTR [rdx+0x58]
  4aa415:	48 89 d7             	mov    rdi,rdx
  4aa418:	ff d0                	call   rax
  4aa41a:	48 89 c2             	mov    rdx,rax
  4aa41d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa421:	48 89 50 68          	mov    QWORD PTR [rax+0x68],rdx
  4aa425:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa429:	48 8d 90 88 00 00 00 	lea    rdx,[rax+0x88]
  4aa430:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa434:	48 8d 88 80 00 00 00 	lea    rcx,[rax+0x80]
  4aa43b:	8b 45 18             	mov    eax,DWORD PTR [rbp+0x18]
  4aa43e:	48 89 ce             	mov    rsi,rcx
  4aa441:	89 c7                	mov    edi,eax
  4aa443:	e8 ae cf ff ff       	call   4a73f6
  4aa448:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  4aa44b:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  4aa44f:	74 63                	je     4aa4b4
  4aa451:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa455:	8b 55 20             	mov    edx,DWORD PTR [rbp+0x20]
  4aa458:	89 d6                	mov    esi,edx
  4aa45a:	48 89 c7             	mov    rdi,rax
  4aa45d:	e8 7a 17 00 00       	call   4abbdc
  4aa462:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  4aa465:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  4aa469:	74 49                	je     4aa4b4
  4aa46b:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  4aa46f:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4aa472:	41 b8 04 00 00 00    	mov    r8d,0x4
  4aa478:	48 89 d1             	mov    rcx,rdx
  4aa47b:	ba 07 00 00 00       	mov    edx,0x7
  4aa480:	be 01 00 00 00       	mov    esi,0x1
  4aa485:	89 c7                	mov    edi,eax
  4aa487:	e8 3c 0b fa ff       	call   44afc8
  4aa48c:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  4aa48f:	83 7d f4 ff          	cmp    DWORD PTR [rbp-0xc],0xffffffff
  4aa493:	74 1f                	je     4aa4b4
  4aa495:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa499:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4aa49c:	89 50 28             	mov    DWORD PTR [rax+0x28],edx
  4aa49f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa4a3:	c7 80 98 00 00 00 00 	mov    DWORD PTR [rax+0x98],0x0
  4aa4aa:	00 00 00 
  4aa4ad:	c7 45 f0 01 00 00 00 	mov    DWORD PTR [rbp-0x10],0x1
  4aa4b4:	83 7d f0 00          	cmp    DWORD PTR [rbp-0x10],0x0
  4aa4b8:	75 4f                	jne    4aa509
  4aa4ba:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa4be:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4aa4c2:	48 85 c0             	test   rax,rax
  4aa4c5:	74 2b                	je     4aa4f2
  4aa4c7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa4cb:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4aa4cf:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa4d2:	48 83 c0 10          	add    rax,0x10
  4aa4d6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa4d9:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4aa4dd:	48 8b 52 58          	mov    rdx,QWORD PTR [rdx+0x58]
  4aa4e1:	48 89 d7             	mov    rdi,rdx
  4aa4e4:	ff d0                	call   rax
  4aa4e6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa4ea:	48 c7 40 58 00 00 00 	mov    QWORD PTR [rax+0x58],0x0
  4aa4f1:	00 
  4aa4f2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa4f6:	c7 40 60 00 00 00 00 	mov    DWORD PTR [rax+0x60],0x0
  4aa4fd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa501:	48 c7 40 68 00 00 00 	mov    QWORD PTR [rax+0x68],0x0
  4aa508:	00 
  4aa509:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  4aa50c:	c9                   	leave
  4aa50d:	c3                   	ret
